# Reproducible simulation benchmark and AI ablation

This public harness measures the **existing v3 demo**, without modifying its controllers, application or any OPC submission material. The protocol and model/runtime hashes are versioned alongside the runner.

## What it measures

- Four synthetic road conditions: tight S-bend, tight hairpin, pose blackout and wide control.
- Five frozen policies: the original controller and the four shipped presets.
- Twelve public replication seeds, disjoint from the shipped practice and stress seeds. Each of the 240 course/policy/seed runs is repeated twice and must reproduce its complete trace hash and metrics.
- 120 additional stale-pose-stop and obstacle-shield probe runs.
- Twelve authored English/Chinese goals, covering explicit requests and paraphrases. The shipped keyword classifier and real bundled Qwen model choose from the **same four policies**. An explicitly selected preset is provided as a non-AI reference.

The AI component under test is **goal-to-preset selection**, the function used during the mission's build stage. This is not a benchmark of every agent stage, arbitrary code generation or autonomous controller optimization.

## Reproduce

Install the [public v3 demo](../DOWNLOAD.md). Download this repository's documentation/source ZIP separately, or clone it. Use the desktop's bundled Node executable, so no separate Node installation is needed. In an allowed PowerShell session, replace the two paths below:

```powershell
$app = 'E:\RoboGenesis-Demo-v3\RoboGenesis-Demo'
$repo = 'E:\robogenesis-demo-main'
& "$app\RoboGenesis\resources\desktop\node.exe" "$repo\Benchmarks\run.cjs" --app "$app" --out 'E:\rg-results-live' --ai live
```

Use a **new output directory** each time. Live mode hashes the bundled model before running it and only uses its loopback endpoint. It makes no paid/cloud model requests. Errors are recorded as errors; they are never replaced with fabricated AI answers. The twelve calls can take longer on slower CPUs. Keep the model, DLLs, runtime and notices intact.

To repeat the simulator and score the published recorded choices without calling a model:

```powershell
& "$app\RoboGenesis\resources\desktop\node.exe" "$repo\Benchmarks\run.cjs" --app "$app" --out 'E:\rg-results-replay' --ai replay --replay "$repo\Benchmarks\Results\decisions.json"
```

Replay mode is **not a fresh AI test**. It reproduces the stored decisions and deterministic simulation. For a simulation/rules-only run, use `--ai off`. A changed runtime or model is rejected, rather than silently compared with the pinned result.

Outputs: `results.json` contains per-seed metrics, world/trace hashes, policies, selector decisions and environment; `summary.csv` contains aggregate simulation metrics; `decisions.json` contains the live model's categorical choices, token counts and latency. Raw user files, session credentials and OPC materials are not collected.

## Metrics and interpretation

The shipped independent verifier calculates time-weighted tracking RMSE, completion outcome, steering activity and probe quantities. The harness additionally calculates body clearance at emitted 20 Hz trace samples; that is not a continuous-time minimum or a physical safety guarantee. Lap-time/RMSE means are reported for completed runs only. Always inspect finish counts and individual failures as well: an early lane exit cannot win by being fast.

Compare candidate and baseline **on the same seeds**. Do not subtract averages over different sets of finished runs to claim an improvement; use the per-seed rows and matched-finish comparisons in the report. The dedicated stopping probe measures stopping distance; a preset named `stop` is not assumed to have the shortest distance just because of its name.

The seeds and goals are public and project-authored. They support replication, not a blinded external estimate of generalization. Labels identify the requested intent, not the safest or best-performing policy on every road. An oracle/operator-selected preset is a reference, not measured human performance or time savings. A richer rules system could also handle these twelve examples. There is no claim of superiority over all non-AI approaches.

Read the [actual results and failures](REPORT.md). Frozen data is in [Results](Results/). No physical-robot, production-security, commercial or universal-compatibility claim follows from this benchmark.

## Harness tests

```powershell
& "$app\RoboGenesis\resources\desktop\node.exe" --test "$repo\Benchmarks\test.cjs"
```

The tests reject misleading averages for failures, check clearance arithmetic and protocol/CLI validation. Full repeated-trace checks happen when the real simulator runs.
