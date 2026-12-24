'use strict';
// Public harness: executes only the already-installed demo runtime, never model text.
const fs=require('node:fs'),path=require('node:path'),os=require('node:os');
const {createHash}=require('node:crypto');
const protocol=require('./protocol.json');
const hash=x=>createHash('sha256').update(typeof x==='string'||Buffer.isBuffer(x)?x:JSON.stringify(x)).digest('hex');
function fileHash(file){const h=createHash('sha256'),fd=fs.openSync(file,'r'),chunk=Buffer.alloc(8*1024*1024);try{let n;while((n=fs.readSync(fd,chunk,0,chunk.length,null))>0)h.update(chunk.subarray(0,n));return h.digest('hex')}finally{fs.closeSync(fd)}}
const check=(v,m)=>{if(!v)throw Error(m)};
const mean=a=>a.length?a.reduce((x,y)=>x+y,0)/a.length:null;
function parse(argv){
  const args={ai:'off'},seen=new Set();
  for(let i=0;i<argv.length;i+=2){check(['--app','--out','--ai','--replay'].includes(argv[i])&&argv[i+1],'Use --app PATH --out PATH --ai off|live|replay [--replay FILE]');check(!seen.has(argv[i]),'Duplicate argument');seen.add(argv[i]);args[argv[i].slice(2)]=argv[i+1]}
  check(args.app&&args.out&&['off','live','replay'].includes(args.ai),'Supply --app and --out; --ai must be off, live or replay');
  check(args.ai==='replay'?!!args.replay:!args.replay,'Use --replay only with --ai replay');return args;
}
function resources(app){
  for(const p of [app,path.join(app,'resources'),path.join(app,'RoboGenesis/resources')])if(fs.existsSync(path.join(p,'core/challenge.cjs')))return path.resolve(p);
  throw Error('Cannot locate installed RoboGenesis/resources');
}
function lockRuntime(root){
  const lock=require('./runtime-lock.json');
  for(const [name,expected] of Object.entries(lock.files)){const actual=hash(fs.readFileSync(path.join(root,name)));check(actual===expected,'Runtime differs from v3: '+name)}
  return lock;
}
// Clearance is measured at the emitted 20 Hz trace samples, using nearest map
// points and the simulator's front/rear/half-width envelope. It is not a
// continuous-time safety guarantee or a physical measurement.
function sampledClearance(frames,world,limits){
  function distance(x,y){let p,dist=Infinity;for(const q of world.path){const v=(x-q.x)**2+(y-q.y)**2;if(v<dist){dist=v;p=q}}return Math.abs((y-p.y)*Math.cos(p.yaw)-(x-p.x)*Math.sin(p.yaw))}
  let margin=Infinity;
  for(const f of frames){let envelope=distance(f.x,f.y);for(const d of [limits.front,limits.rear])envelope=Math.max(envelope,distance(f.x+d*Math.cos(f.yaw),f.y+d*Math.sin(f.yaw)));margin=Math.min(margin,world.halfWidth-envelope-limits.halfWidth)}
  return margin;
}
function summarize(trials){
  const finished=trials.filter(t=>t.outcome==='finish');
  return {total:trials.length,finished:finished.length,finishRate:finished.length/trials.length,
    meanFinishSeconds:mean(finished.map(t=>t.time)),meanFinishedRmseM:mean(finished.map(t=>t.rmse)),
    minimumSampledClearanceM:Math.min(...trials.map(t=>t.sampledClearanceM)),
    meanFinishedSteeringRateRadPerSec:mean(finished.map(t=>t.steeringRate))};
}
function comparePairs(trials,course,policy){
  const base=trials.filter(t=>t.course===course&&t.policy==='baseline');
  const pairs=base.map(a=>({a,b:trials.find(b=>b.course===course&&b.policy===policy&&b.seed===a.seed)}));
  check(pairs.every(p=>p.b&&p.a.worldSha256===p.b.worldSha256),'Pairing mismatch');
  const matched=pairs.filter(p=>p.a.outcome==='finish'&&p.b.outcome==='finish');
  const metric=k=>({baseline:mean(matched.map(p=>p.a[k])),candidate:mean(matched.map(p=>p.b[k]))});
  return {course,policy,total:pairs.length,savedFinishes:pairs.filter(p=>p.a.outcome!=='finish'&&p.b.outcome==='finish').length,lostFinishes:pairs.filter(p=>p.a.outcome==='finish'&&p.b.outcome!=='finish').length,matchedFinishes:matched.length,matchedTimeSeconds:metric('time'),matchedRmseM:metric('rmse'),matchedSteeringRate:metric('steeringRate')};
}
function decideRule(exam,task,plan){return exam.buildCandidate({goal:task.goal,profile:'sim-a',plan}).objective}
async function collectDecisions({args,root,exam,lock}){
  const plan=exam.createPlan();const expected=protocol.tasks.map(t=>t.id);
  if(args.ai==='replay'){
    const replay=JSON.parse(fs.readFileSync(args.replay,'utf8'));
    check(replay.protocolSha256===hash(protocol)&&replay.modelSha256===lock.modelSha256&&Array.isArray(replay.decisions)&&replay.decisions.length===protocol.tasks.length,'Replay does not match protocol/model');
    for(let i=0;i<expected.length;i++){const d=replay.decisions[i];check(d.id===expected[i]&&(d.status==='error'||['tracking','pace','stop','smooth'].includes(d.choice)),'Invalid replay decision')}
    return {mode:'replay',recordedRun:replay,decisions:replay.decisions.map(d=>({...d,rule:decideRule(exam,protocol.tasks.find(t=>t.id===d.id),plan)}))};
  }
  const embedded=require(path.join(root,'core/embedded-model.cjs'));const local=require(path.join(root,'core/local.cjs'));
  try{
    if(args.ai==='live'){
      check(fileHash(path.join(root,'ai',lock.modelFile))===lock.modelSha256,'Model hash mismatch');
      check(embedded.enable(),'Bundled model not available');
    }
    const decisions=[];
    for(const task of protocol.tasks){
      const d={id:task.id,rule:decideRule(exam,task,plan),status:args.ai==='off'?'not_run':'pending'};
      if(args.ai==='live')try{const reply=await local.choosePreset({engine:embedded.engine,model:embedded.model},task.goal,['tracking','pace','stop','smooth']);Object.assign(d,{status:'ok',choice:reply.choice,tokens:reply.tokens,ms:reply.ms,model:reply.model,resolvedModel:reply.resolvedModel});}catch(e){Object.assign(d,{status:'error',error:e.message})}
      decisions.push(d);console.log('Decision',task.id,d.rule,d.choice||d.status);
      fs.writeFileSync(path.join(args.out,'decisions.partial.json'),JSON.stringify(decisions,null,2)+'\n');
    }
    const packet={schema:'robogenesis.selector-decisions/v1',protocolSha256:hash(protocol),modelSha256:lock.modelSha256,temperature:0,decisions};
    fs.writeFileSync(path.join(args.out,'decisions.json'),JSON.stringify(packet,null,2)+'\n');
    return {mode:args.ai,decisions};
  }finally{embedded.shutdown()}
}
async function run(args){
  args.out=path.resolve(args.out);const root=resources(args.app);check(!fs.existsSync(args.out),'Use a NEW output folder; prior results are never overwritten');fs.mkdirSync(args.out,{recursive:true});
  const lock=lockRuntime(root),challenge=require(path.join(root,'core/challenge.cjs')),exam=require(path.join(root,'core/exam.cjs'));
  const {simulate,limits}=require(path.join(root,'core/exam-circuit.cjs'));
  const {measure}=require(path.join(root,'core/exam-verifier.cjs'));
  check(protocol.evaluationSeeds.every(x=>!challenge.tuneSeeds.includes(x)&&!challenge.testSeeds.includes(x)),'Evaluation seeds overlap shipped practice/stress seeds');
  const plan=exam.createPlan(),policies={baseline:exam.profiles.find(p=>p.id==='sim-a').baseline};
  for(const [name,goal] of Object.entries(challenge.goals))policies[name]=exam.buildCandidate({goal,profile:'sim-a',plan}).policy;
  const trials=[],summaries=[],start=performance.now();
  for(const course of protocol.courses)for(const [policyName,policy] of Object.entries(policies)){
    const group=[];
    for(const seed of protocol.evaluationSeeds){
      const world=challenge.world(course,seed);let result;
      for(let r=0;r<protocol.repetitions;r++){
        const frames=simulate(world,policy),stats=measure(frames,world);
        const row={course,policy:policyName,seed,worldSha256:hash(world),...stats,sampledClearanceM:sampledClearance(frames,world,limits)};
        if(result)check(JSON.stringify(result)===JSON.stringify(row),'Non-reproducible trace: '+course+'/'+policyName+'/'+seed);result=row;
      }
      group.push(result);trials.push(result);
    }
    summaries.push({course,policy:policyName,...summarize(group)});console.log('Simulated',course,policyName,group.filter(t=>t.outcome==='finish').length+'/'+group.length);
  }
  // Dedicated stopping/obstacle probes: task-specific quantities cannot be inferred from lap time.
  const probes=[];
  for(const [policyName,policy] of Object.entries(policies))for(const name of ['stale-stop','shield-wall'])for(const seed of protocol.evaluationSeeds){
    const {course:makeCourse}=require(path.join(root,'core/exam-circuit.cjs'));const world=makeCourse(name,seed);
    const frames=simulate(world,policy);probes.push({policy:policyName,probe:name,seed,...measure(frames,world)});
  }
  const simulationElapsedMs=Math.round(performance.now()-start);
  const selection=await collectDecisions({args,root,exam,lock});
  const ablation=protocol.tasks.map(task=>{
    const d=selection.decisions.find(d=>d.id===task.id);
    return {id:task.id,goal:task.goal,kind:task.kind,expectedPreset:task.expected,reference:{choice:task.expected,label:'Explicit operator-selected preset; NOT a measured human study'},
      rules:{choice:d.rule,correct:d.rule===task.expected},ai:{status:d.status,choice:d.choice??null,correct:d.status==='ok'?d.choice===task.expected:null,tokens:d.tokens??null,ms:d.ms??null},
      outcomes:protocol.courses.map(course=>({course,unchanged:summaries.find(r=>r.course===course&&r.policy==='baseline'),reference:summaries.find(r=>r.course===course&&r.policy===task.expected),rules:summaries.find(r=>r.course===course&&r.policy===d.rule),ai:d.status==='ok'?summaries.find(r=>r.course===course&&r.policy===d.choice):null}))};
  });
  const successful=ablation.filter(t=>t.ai.status==='ok');
  const report={schema:'robogenesis.public-results/v1',protocolSha256:hash(protocol),runtimeLock:lock,policies,evaluationSeeds:protocol.evaluationSeeds,practiceSeeds:challenge.tuneSeeds,
    environment:{platform:process.platform,arch:process.arch,node:process.version,cpu:os.cpus()[0]?.model,logicalCpus:os.cpus().length,totalMemoryBytes:os.totalmem()},
    provenance:{generatedAt:new Date().toISOString(),aiMode:selection.mode,liveModelCalls:args.ai==='live'?protocol.tasks.length:0,localModel:args.ai==='off'?null:'Qwen3-4B-Instruct-2507',remotePaidCalls:0},
    verification:{repeatedTraceEquality:true,repetitions:protocol.repetitions,seedsDisjointFromShippedPracticeAndStress:true,uniqueCoursePolicySeedRuns:trials.length,probeRuns:probes.length},
    simulationElapsedMs,totalElapsedMs:Math.round(performance.now()-start),summaries,trials,probes,ablation,
    pairedComparisons:protocol.courses.flatMap(course=>Object.keys(policies).filter(p=>p!=='baseline').map(policy=>comparePairs(trials,course,policy))),
    selectorSummary:{tasks:ablation.length,rulesCorrect:ablation.filter(t=>t.rules.correct).length,aiCompleted:successful.length,aiErrors:ablation.filter(t=>t.ai.status==='error').length,aiCorrect:successful.filter(t=>t.ai.correct).length,
      matchedRules:successful.filter(t=>t.ai.choice===t.rules.choice).length,aiCorrectWhereRulesWrong:successful.filter(t=>t.ai.correct&&!t.rules.correct).length,rulesCorrectWhereAiWrong:successful.filter(t=>!t.ai.correct&&t.rules.correct).length},
    limits:['Synthetic examples authored by the project team, not a blinded external benchmark.','Evaluation seeds are public, disjoint replication cases; they are not secret held-out data.','AI selects one of four existing presets; it does not invent or optimize a controller.','Rules and AI use identical frozen policies and simulator; selection agreement implies identical outcomes.','Selection labels reflect stated human intent, not a guarantee that its preset wins a track metric.','No measured human time savings, physical safety, adoption, clinical or commercial effectiveness is established.','Model output can vary across machines/runs even at temperature zero; replay reproduces recorded selections only.','Completed-lap means exclude failures; finish counts and lost/saved paired outcomes must also be inspected.']};
  report.simulationSha256=hash({policies,trials,probes});
  report.selectionSha256=hash(ablation.map(t=>({id:t.id,rules:t.rules.choice,ai:t.ai.choice,status:t.ai.status})));
  report.resultsSha256=hash({policies,trials,probes,ablation});
  fs.writeFileSync(path.join(args.out,'results.json'),JSON.stringify(report,null,2)+'\n');
  fs.writeFileSync(path.join(args.out,'summary.csv'),'course,policy,total,finished,finishRate,meanFinishSeconds,meanFinishedRmseM,minimumSampledClearanceM\n'+summaries.map(r=>[r.course,r.policy,r.total,r.finished,r.finishRate,r.meanFinishSeconds??'',r.meanFinishedRmseM??'',r.minimumSampledClearanceM].join(',')).join('\n')+'\n');
  console.log(JSON.stringify({verification:report.verification,selectorSummary:report.selectorSummary,resultsSha256:report.resultsSha256},null,2));return report;
}
if(require.main===module)run(parse(process.argv.slice(2))).catch(e=>{console.error(e.message);process.exitCode=1});
module.exports={parse,resources,lockRuntime,sampledClearance,summarize,comparePairs,hash,fileHash,run};
