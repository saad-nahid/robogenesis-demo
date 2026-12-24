# Results: what improved, and what did not

**Published 24 December 2026. Existing demo snapshot: demo-2026.12.20-v3.** These are project-authored, synthetic replication cases and a small language-selection ablation. They are not independent customer evidence or a claim of superior physical-robot performance.

## Reproducibility

The protocol tests 4 courses × 5 policies × 12 public seeds = **240 distinct runs**, repeated twice per invocation. Complete trace hashes and measured outputs agreed. Another **120 safety-probe runs** cover stopping after stale pose and obstacle-shield intervention. All 120 probes passed their existing synthetic gate. This does not imply the road scenarios all passed.

Two fresh local-model starts and a separate recorded-choice replay reproduced the same simulation/probe metrics and the same categorical selections. Model timings and token usage are retained separately and are not assumed deterministic. The verification [receipt](Results/replication.json) records stable simulation and selection digests. Raw original live results have not been rewritten into replay results.

## Completion results — include failures

| Course | Original | Tracking | Pace | Stop | Smooth |
|---|---:|---:|---:|---:|---:|
| chicane | 6/12 | 12/12 | 12/12 | 12/12 | 0/12 |
| turn | 3/12 | 12/12 | 12/12 | 12/12 | 0/12 |
| outage | 0/12 | 0/12 | 0/12 | 0/12 | 0/12 |
| control | 12/12 | 12/12 | 12/12 | 12/12 | 12/12 |

**Unresolved failures:** all five policies fail to finish the pose-blackout course on these twelve seeds. The smooth preset fails every tight S-bend and tight-hairpin run. Do not present this build as handling every condition. Existing mission qualification gates must still be respected; a goal-correct model answer is not permission to adopt a failing policy.

The fixed tracking preset improves completion over the original on the two tight tracks. That gain comes from the **already shipped preset**, not from the language model inventing a better controller.

## Paired tracking-preset measurements

| Course | Matched completed pairs | Tracking RMSE before → after | Time before → after | Saved / lost finishes |
|---|---:|---|---|---|
| chicane | 6 | 43.06 → 12.80 mm | 6.20 → 6.36 s | 6 / 0 |
| turn | 3 | 22.70 → 7.00 mm | 7.38 → 7.43 s | 9 / 0 |
| outage | 0 | n/a → n/a mm | n/a → n/a s | 0 / 0 |
| control | 12 | 44.47 → 13.53 mm | 6.08 → 6.25 s | 0 / 0 |

Before/after means use only seeds where **both** policies finished, avoiding comparison of unlike survivor sets. Finish-count gains/losses are shown separately. Tracking RMSE is time-weighted by the shipped verifier. The raw result also includes sampled body clearance, steering activity and separate stopping quantities. It is possible to trade time against tracking precision; no single metric is called universally best.

## Does the AI add value?

The same twelve goals were given to the shipped non-AI keyword classifier and to the bundled **Qwen3-4B-Instruct-2507, Q4_K_M**, temperature zero. Both selected from exactly the same four presets. An explicit preset chosen according to the authored goal label is the reference; it is not a measured human test.

| Input subset | Keyword selector | Local AI | Number of goals |
|---|---:|---:|---:|
| Explicit English | 4/4 | 4/4 | 4 |
| English paraphrases | 1/4 | 4/4 | 4 |
| Chinese requests | 1/4 | 4/4 | 4 |
| Total | **6/12** | **12/12** | **12** |

The second fresh model start produced the same choices. In the primary run, median request latency was **1.75 seconds**; the first request was **5.13 seconds**. These are local selector request timings on the recorded host, not end-to-end human task times or a cross-hardware speed claim. Rules require no inference.

**Supported finding:** on these twelve examples, the local AI handled natural-language paraphrases and Chinese requests better than the shipped keyword matcher. Its narrow demonstrated value is **intent interpretation**.

**Not established:** that AI outperforms explicit preset selection, a stronger non-AI classifier, human engineers, unrestricted optimization or every controller metric. A richer dictionary could cover these same examples. These goals were authored by the project team; they are not a blinded representative test set. Selecting smooth correctly still produces failed tight-track runs. Safety and suitability need separate verification.

## Artifacts and repeat instructions

- [Protocol](protocol.json), [runtime/model hashes](runtime-lock.json), [runner](run.cjs), [method and commands](README.md).
- [Primary live run](Results/results.json), [second live run](Results/live-repeat.json), [recorded model decisions](Results/decisions.json).
- [Independent deterministic replay](Results/replay.json), [replication checks](Results/replication.json), [CSV summary](Results/summary.csv).
- Host: 11th Gen Intel(R) Core(TM) i7-11850H @ 2.50GHz; Node v24.20.0; Windows x64. Exact non-identifying environment information is in the raw results.

No paid cloud API calls were made. The harness uses synthetic data and the existing downloaded demo; no private workspace, customer data or OPC materials are included. The original software release and submitted OPC files were not modified.

## Next evidence needed

1. Fix and revalidate pose-blackout behavior and tight-track smooth-policy feasibility in a separately versioned application build.
2. Evaluate unseen user-authored requests and richer non-AI baselines before making a general language-performance claim.
3. Have independent users reproduce the benchmark and complete installation without coaching.
4. Validate a specific real-data or hardware use case before claiming simulation-to-real accuracy.
