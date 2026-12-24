'use strict';
const {test}=require('node:test'),assert=require('node:assert/strict');
const {parse,summarize,sampledClearance,hash,comparePairs}=require('./run.cjs');
const protocol=require('./protocol.json');
test('failure is not counted as a fast finish',()=>{
 const s=summarize([{outcome:'boundary',time:1,rmse:0,sampledClearanceM:-0.01,steeringRate:0},{outcome:'finish',time:10,rmse:.1,sampledClearanceM:.03,steeringRate:.2}]);
 assert.equal(s.finishRate,.5);assert.equal(s.meanFinishSeconds,10);assert.equal(s.meanFinishedRmseM,.1);assert.equal(s.minimumSampledClearanceM,-.01);
});
test('all-failure group has no invented finish time or RMSE',()=>{
 const s=summarize([{outcome:'boundary',time:1,rmse:.1,sampledClearanceM:-.01,steeringRate:.1}]);assert.equal(s.meanFinishSeconds,null);assert.equal(s.meanFinishedRmseM,null);
});
test('sampled clearance accounts for front and rear body envelope',()=>{
 const world={path:[{x:0,y:0,yaw:0},{x:1,y:0,yaw:0}],halfWidth:.5};
 assert(Math.abs(sampledClearance([{x:0,y:.1,yaw:0}],world,{front:.2,rear:-.1,halfWidth:.1})-.3)<1e-10);
});
test('protocol identifies examples and unique positive public seeds',()=>{
 assert.equal(new Set(protocol.tasks.map(t=>t.id)).size,12);assert.equal(new Set(protocol.evaluationSeeds).size,12);assert(protocol.evaluationSeeds.every(n=>Number.isSafeInteger(n)&&n>0));
 assert(protocol.tasks.every(t=>['tracking','pace','stop','smooth'].includes(t.expected)));assert.equal(hash(protocol).length,64);
});
test('CLI does not silently downgrade live inference or accept unknown options',()=>{
 assert.throws(()=>parse(['--app','x','--out','y','--ai','fake']));assert.throws(()=>parse(['--app','x','--out','y','--replay','z']));assert.throws(()=>parse(['--app','x','--out','y','--unknown','z']));
 assert.throws(()=>parse(['--app','x','--out','y','--ai','live','--ai','off']));
});
test('paired improvement excludes survivor bias and exposes lost finishes',()=>{
 const trial=(policy,seed,outcome,rmse)=>({course:'c',policy,seed,outcome,worldSha256:String(seed),time:10,rmse,steeringRate:.1});
 const data=[trial('baseline',1,'finish',.1),trial('tracking',1,'finish',.05),trial('baseline',2,'boundary',.9),trial('tracking',2,'finish',.2),trial('baseline',3,'finish',.1),trial('tracking',3,'boundary',.3)];
 const r=comparePairs(data,'c','tracking');assert.equal(r.matchedFinishes,1);assert.equal(r.matchedRmseM.baseline,.1);assert.equal(r.matchedRmseM.candidate,.05);assert.equal(r.savedFinishes,1);assert.equal(r.lostFinishes,1);
 data[1].worldSha256='different';assert.throws(()=>comparePairs(data,'c','tracking'));
});
