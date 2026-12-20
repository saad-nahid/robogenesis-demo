# RoboGenesis AI · Your first robotics lab

[![Workshop cover showing the simulated S-bend](Workshop-cover.jpg)](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/Workshop-preview.mp4)

[Watch the preview](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/Workshop-preview.mp4) · [Chapters](Chapters.md) · [English and Chinese transcript](Transcript.md) · [English captions](Workshop.en.srt) · [中文字幕](Workshop.zh-Hans.srt)

**4 min 24 s · 8 chapters · Windows x64.** Start with [the Windows software release](https://github.com/saad-nahid/robogenesis-demo/releases/tag/demo-2026.12.20-v3). The examples use a local workspace and synthetic data. The two [exercise recordings](#follow-the-experiments) are included with this guide.

[Watch/download 1080p](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/RoboGenesis-Quickstart-v3-1080p.mp4) · [Optional 1440p HQ](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/RoboGenesis-Quickstart-v3-1440p.mp4)

Both the 1080p and 1440p MP4s have eight chapter markers, English audio, visible Simplified Chinese subtitles and selectable English and Chinese tracks. If you see Chinese twice, turn off the additional subtitle track. The preview above shows chapter 3.

| Time | Chapter | What to check |
|---|---|---|
| 00:00 | [Download and launch · 下载与启动](Transcript.md#step-01) | Verify all four downloads and open the portable Windows app. |
| 00:36 | [Set up an experiment · 新建实验](Transcript.md#step-02) | Keep a new S-bend test separate from the three built-in samples. |
| 01:01 | [Find the first mistake · 定位第一次偏离](Transcript.md#step-03) | Locate the first lane exit, compare both runs and scrub the replay. |
| 01:38 | [Change one line of Python · 只改一行 Python](Transcript.md#step-04) | Reduce the limit, run the controller again and check the time cost. |
| 02:05 | [Measure the drift · 测量侧向偏移](Transcript.md#step-05) | Match the two CSV recordings at 2.000 s. |
| 02:28 | [Run the local agent · 运行本地智能体](Transcript.md#step-06) | Connect Qwen, give it a goal and watch the activity log. |
| 03:07 | [Compare before adopting · 先验证，再采纳](Transcript.md#step-07) | Check the failure case, three recipient decisions and the exported report. |
| 03:39 | [Share a case and reopen · 授权读取与重新打开](Transcript.md#step-08) | Limit the read scope, revoke access and reopen the saved mission. |

## Get the Windows demonstration

1. Use a 64-bit Windows computer with Microsoft Edge WebView2. Allow about 10 GB free for the parts, combined archive and extracted folder, plus space for your work.
2. On the [project page](https://github.com/saad-nahid/robogenesis-demo), select **Download v3** or open [the v3 release](https://github.com/saad-nahid/robogenesis-demo/releases/tag/demo-2026.12.20-v3) and expand **Assets**. Skip the automatic source archives. Save these four files in one new local folder, keeping their original names.

| Required file | Bytes |
|---|---:|
| `RoboGenesis-Demo-Windows-x64-v3.zip.part01` | 1,800,000,000 |
| `RoboGenesis-Demo-Windows-x64-v3.zip.part02` | 854,375,215 |
| `Download-manifest.json` | 635 |
| `Join-Demo.ps1` | 1,686 |

3. Read the helper and confirm its source before using it. In the download folder, right-click a blank area, choose **Open in Terminal**, and use PowerShell. Run `.\Join-Demo.ps1` once. Allow time for both part checks, assembly, the complete ZIP check and extraction. Wait for **Verified and extracted**.
4. Open `Extracted-Demo/RoboGenesis-Demo/Open RoboGenesis.cmd`. Keep the application, resources and notices together. This is a portable unsigned prototype. The included local exercises need no cloud sign-in or paid API key.
5. On first launch, open **Evidence** in **RoboGenesis demonstration project**. Check that `synthetic-motion.csv` contains three samples. If you already have local work, use **Projects** to select the demonstration project.

The SHA-256 digest of the complete 2,654,375,215-byte archive is `104b79672d2cfda228a3a40edff23ab7e840a18db15cfdab0fb272300fefcaa3`.

### If you get stuck

- Wait for all four files to finish downloading before you run the helper. For a missing, incomplete or mismatched part, replace the named file from the same release.
- For an existing archive or extraction folder, use the verified application you already extracted or repeat in a fresh folder. Avoid overwriting saved work.
- If your computer blocks the unsigned application or the script, keep the protection enabled. Consult your administrator or ask the publisher for another supported delivery.
- In Stopping lab, compare the recorded requests with the motion checks. Reproducing an input does not guarantee the same stopping point.

## Follow the experiments

- **Create a project.** On Home, choose New project. Use “S-bend review” and a testable goal. Check the vehicle and software revision before the first action or upload.
- **Compare two controllers.** Open Studio and use Lane exit and Compare runs. As an additional exercise in Blind crossing lab, run the same seven pairs at approach caps of 1.00 and 1.05 m/s. Check the smallest gap and the empty-aisle time cost together. The displayed exercise has two criteria.
- **Edit and replay.** In Workstation → Simulation select S-bend and the Compare camera. Run comparison, press Play and pause. Use the time slider and step button. To try your own track after the replay, in Transform, edit a waypoint and apply the change. Undo it before adjusting the speed cap in Physics. Use Export simulation to keep the configuration and result.
- **Run Python.** Select Control → Run Python on the starter. Change the speed cap from 1.6 to 1.2 without changing steering. Run again and compare tracking error, minimum clearance and duration. The controller uses a restricted runtime. The workstation terminal accepts commands such as `seek 2.3`. Use File → Exit workstation to leave.
- **Inspect recordings.** Download [01-reference.csv](Sample/01-reference.csv) and [02-offset.csv](Sample/02-offset.csv). They are synthetic examples made for this workshop. Import both in Evidence and acknowledge local processing for these files. In Signals, set each source to 2.000 s. The Y values are 0 and 0.12 m. Use the time slider for position comparisons. Inspect peak follows speed.
- **Connect locally.** Select Models → Qwen3 → Find models. Select the bundled Qwen3 model and choose Test & connect. Wait for the success message. In Ask agent, verify the local provider and enter the request below.

> Run a full agent mission on the S-bend. Compare tracking errors and validate a better controller.

Check the Tight S-bend challenge and read the scope of the simulation approval. Select **Start autonomous run** and remain on the page. The local model chooses among supported actions. The simulator scores them. The mission has its own project and may take several minutes on a CPU.

## Inspect a negative result

Open the comparison, sealed exam, Fleet Brain and Runs. In the filmed run the original finished 16 of 24 S-bend trials and the selected controller finished 24. Both failed the pose-blackout trials. Atlas B adopted the skill in simulation, Atlas D regressed and Delta C was incompatible. Other runs may differ. Use the failure receipt to distinguish a rejected test from a software crash. Never interpret an incompatible drive as a successful test or a hardware approval.

Select Runs → Export JSON for a local report. Review the contents before sharing. Reopen the app under the same Windows account, select Projects and the saved agent case, then verify its comparison on Home and its receipts in Runs.

## Optional MCP exercise

Use only the synthetic sample project in this exercise. A connector grants access to case data. It does not control a physical robot.

1. Return to the demonstration project. In Models → MCP select the configuration format for your trusted local host. Read the access notice. A host may send data to its model provider.
2. Choose Create connector. For this synthetic example only, allow log and telemetry reads. Leave dataset, simulation-summary and task-suggestion options off. Confirm the scoped connection. Access lasts up to seven days unless revoked or renewed.
3. Copy the generated settings into the host’s local MCP configuration. Merge only the relevant entry, keep the app open and restart the host. Do not share the host configuration, credential folder, local paths or tokens. No external host is installed as part of this exercise.
4. The Codex format on screen illustrates a host configuration. The recorded local test client ran `initialize`, `notifications/initialized` and `tools/list`. Its five available tools were `find_cases`, `case_brief`, `inspect_evidence`, `read_run` and `skill_compatibility`. Permissions can change what each read returns.
5. Ask the client to find the permitted case and read its brief. Use the returned case and file references to inspect the interval from 0 to 0.2 s. For this file the three speed samples are 0, 0.25 and 0.1. If sample access is missing, check the active case, scope, connection status and the file reference. Only grant permissions needed for your own authorized data.
6. Click Revoke, confirm, and check that a fresh read fails. Restart the host when changing permissions. This local test did not operate hardware.

## Scope and production

The public demonstration edition includes local simulation, the example workspace, the model, a restricted controller runtime and a scoped MCP bridge. Live ROS, Gazebo, physical robots and external assistants require separate setup. Video frame decoding is excluded from v3. Cloud inference is outside this local exercise. The sample results describe software runs only.

The recordings show the frozen v3 desktop worker in isolated Chromium sessions. The opening shows the published v3 repository and its release page. Page layout and additional assets may change. The four asset digests match the parts, script and manifest used in the local extraction test. The command, result and launch path are illustrated from that test. The extracted application passed its native self-test. The MCP results are illustrated from a local test client. Control positions come from the app. The pointer and typing effects are editorial overlays. Long waits are shortened. Replay motion is sampled from the simulator timeline. Local configuration paths and legacy labels have been masked. AI-assisted production includes synthetic English narration with Kokoro af_heart, original Blender CGI, graphics and a synthesized score.

English speech uses the locally rendered [af_heart preset](https://huggingface.co/hexgrad/Kokoro-82M/blob/main/VOICES.md) of [Kokoro-82M](https://huggingface.co/hexgrad/Kokoro-82M). The publisher lists Apache-2.0 and credits training sources including Koniwa and SIWIS. This guide contains rendered speech only. No voice weights, runtime or credentials accompany the video.

## 中文速览

本指南演示 Windows 版 demo-2026.12.20-v3，时长 4 分 24 秒。打开[正式发布页面](https://github.com/saad-nahid/robogenesis-demo/releases/tag/demo-2026.12.20-v3)，从 Assets 下载上表中的四个文件。自动打包的源码不含应用。画面中的网页于发布后录制，命令和路径根据本地解压验证过程绘制。

本片使用本地合成英文配音 Kokoro af_heart、原创三维场景与软件仿真。指针和输入效果为后期标注，等待过程已缩短。

请将两个分卷、`Download-manifest.json` 和 `Join-Demo.ps1` 放在同一新文件夹中，使用 PowerShell 运行脚本，校验并解压后打开 `Open RoboGenesis.cmd`。本地演示无需云端账号或密钥。请保持系统防护开启。

先创建独立项目，再进入 Studio 和 Workstation。每次只改一个参数，同时检查误差、间距与耗时。导入两份样例，在第 2 秒对齐比较。连接内置 Qwen3，提交上方英文任务，授权前确认范围。任务会生成自己的项目。检查压力测试、独立考核和每辆车的接收结果。关闭并重新打开后，在 Projects 中选择任务项目，查看 Home 与 Runs。

可选的 MCP 练习仅使用演示项目内的三条合成记录。只授权必要的遥测读取，练习结束后撤销连接。不要公开配置、凭证或个人数据。实时 ROS、Gazebo、实体设备和外部客户端需要单独配置。v3 不含视频帧解码功能。所有结果均为软件仿真，不能视为实车安全认证。
