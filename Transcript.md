# RoboGenesis AI · Workshop

Windows x64 · Demonstration edition · Software simulation · demo-2026.12.20-v3

English narration with the local Kokoro af_heart voice and Simplified Chinese subtitles. The footage shows the published v3 GitHub release and a local workspace with synthetic data. The extraction and launch illustrations reflect the tested files. Waiting times are shortened. Click highlights and the MCP result summaries are editorial overlays.

本教程使用本机演示工作区与合成样例，英文旁白由 Kokoro af_heart 合成。画面中的等待时间已缩短，点击提示与 MCP 结果摘要为后期标注。


<a id="step-01"></a>
## 00:00:00  Download and launch  /  下载与启动

**00:00:00 · RoboGenesis AI**  
What makes a robot drift out of its lane?  
机器人为什么会偏离车道？

**00:00:03 · Windows x64**  
We'll test one change in simulation. You'll need WebView2 and ten gigabytes free.  
用仿真测试一次修改。请准备 WebView2 和约 10 GB 空间。

**00:00:08 · Get the Windows demo**  
On GitHub, follow the link to the version three release.  
在 GitHub 点击链接，进入第三版发布页。

**00:00:12 · Save both parts**  
Expand Assets. Download both numbered parts. Ignore the source archives.  
展开 Assets，下载两个分卷，跳过源码压缩包。

**00:00:18 · Four files together**  
Put the download manifest and Join Demo script in that same folder.  
将下载清单和 Join-Demo 脚本存入同一文件夹。

**00:00:22 · Run the helper**  
Open PowerShell there. Review the script, then enter this command.  
在该目录打开 PowerShell，检查脚本后输入这条命令。

**00:00:27 · Verify and extract**  
The helper verifies both parts, joins them and extracts the app.  
脚本会校验两个分卷，合并后解压应用。

**00:00:31 · Launch the demo**  
Inside the extracted demo folder, double-click Open RoboGenesis.  
进入解压后的演示目录，双击 Open RoboGenesis.cmd。


<a id="step-02"></a>
## 00:00:36  Set up an experiment  /  新建实验

**00:00:37 · Check the active project**  
Start on Home. Open Evidence to see the bundled sample.  
从 Home 进入 Evidence，查看自带的示例数据。

**00:00:41 · Three readings**  
We'll use these three readings later. Return Home.  
稍后会用到这三条读数。返回 Home。

**00:00:44 · New project**  
Click New project to keep this experiment separate.  
点击 New project，单独保存这次实验。

**00:00:48 · S-bend review**  
Name it S-bend review. Set a goal you can measure.  
命名为 S-bend review，并设定可衡量的目标。

**00:00:51 · Define the goal**  
Can we reduce tracking error without leaving the lane?  
能否在不驶出车道的前提下降低跟踪误差？

**00:00:55 · Create project**  
Check the vehicle and revision, then click Create project.  
确认车型和版本，再点击 Create project。

**00:00:59 · Track Studio**  
Open Studio in the side rail.  
从侧栏打开 Studio。


<a id="step-03"></a>
## 00:01:01  Find the first mistake  /  定位第一次偏离

**00:01:01 · Lane exit**  
Click Lane exit to jump to the first boundary crossing.  
点击 Lane exit，跳转到首次越界的位置。

**00:01:05 · Compare runs**  
Compare runs. Finishing matters before we compare times.  
选择 Compare runs，先看是否完赛，再比用时。

**00:01:09 · Workstation**  
For a closer look, open Workstation.  
进入 Workstation，仔细查看回放。

**00:01:12 · Course presets**  
Try Hairpin, then switch back to the S-bend.  
试试 Hairpin，再切回 S 弯。

**00:01:16 · Compare camera**  
In the camera menu, choose Compare.  
在相机菜单里选择 Compare。

**00:01:18 · Run comparison**  
Click Run comparison to calculate both paths.  
点击 Run comparison，计算两条路径。

**00:01:22 · Watch the bend**  
Now click Play. Watch for the translucent vehicle separating from the solid one as they enter the bend.  
点击播放，观察半透明车与实心车入弯时如何分离。

**00:01:29 · Scrub the replay**  
Pause and drag back to the turn.  
暂停，向回拖到入弯处。

**00:01:31 · Step forward**  
Step forward to inspect the gap frame by frame.  
点击单步前进，逐帧查看两车间距。

**00:01:35 · Export simulation**  
Export the simulation before editing your controller.  
修改控制器前，先导出仿真结果。


<a id="step-04"></a>
## 00:01:38  Change one line of Python  /  只改一行 Python

**00:01:38 · Control**  
Open Control. Keep the course fixed for a fair comparison.  
进入 Control，保持赛道不变，便于公平比较。

**00:01:43 · Run Python**  
Run the starter Python controller first.  
先运行初始 Python 控制器。

**00:01:45 · Baseline error**  
Its tracking error is seventy-three point nine millimetres.  
初始跟踪误差是 73.9 毫米。

**00:01:49 · Change the speed limit**  
Change one point six to one point two. Leave steering unchanged. Click Run Python again.  
把 1.6 改成 1.2，转向不变，再点 Run Python。

**00:01:56 · Tracking error**  
Error falls to twelve point three millimetres.  
跟踪误差降至 12.3 毫米。

**00:01:59 · The trade-off**  
But the trip takes longer. Which matters more for your task?  
代价是用时更长。你的任务更看重哪一点？

**00:02:03 · Exit workstation**  
Choose File, then Exit workstation.  
在 File 菜单中选择 Exit workstation。


<a id="step-05"></a>
## 00:02:05  Measure the drift  /  测量侧向偏移

**00:02:05 · Evidence**  
Open Evidence to compare two synthetic recordings.  
打开 Evidence，对比两份合成记录。

**00:02:09 · Import files**  
Click Import files. Select both guide samples.  
点击 Import files，选中指南附带的两个样本。

**00:02:13 · Local processing**  
Confirm you can process these files, then import.  
确认有权在本机处理这些文件，然后导入。

**00:02:17 · Signals**  
Open Signals. Compare positions at the same instant.  
打开 Signals，对比同一时刻的位置。

**00:02:21 · Reference at 2 s**  
At two seconds, Y is zero. Switch sources.  
在第 2 秒，Y 为零。切换数据源。

**00:02:24 · Offset at 2 s**  
At two seconds again, we see twelve centimetres of sideways drift.  
同样在第 2 秒，侧向偏移为 12 厘米。


<a id="step-06"></a>
## 00:02:28  Run the local agent  /  运行本地智能体

**00:02:29 · Models**  
Now open Models. We'll ask the local agent for help.  
打开 Models，接下来请本地智能体协助。

**00:02:33 · Built-in Qwen**  
Choose the built-in Qwen model.  
选择内置的 Qwen 模型。

**00:02:35 · Find models**  
Under Local chat model, click Find models.  
在 Local chat model 下点击 Find models。

**00:02:38 · Test and connect**  
Select the model. Click Test and connect.  
选中模型，点击 Test & connect。

**00:02:42 · Check the response**  
Wait for Test passed. We've shortened the wait.  
等待 Test passed。画面已缩短等待时间。

**00:02:45 · Ask agent**  
Click Ask agent. Give it this goal.  
点击 Ask agent，输入下面的目标。

**00:02:48 · Ask a measurable question**  
Run a full agent mission on the S-bend. Compare tracking errors and validate a better controller.  
在 S 弯运行完整任务，对比跟踪误差，验证更合适的控制器。

**00:02:54 · Start autonomous run**  
Press Enter. Review the permissions, then start the autonomous run.  
按回车，核对权限，再点击 Start autonomous run。

**00:02:59 · Activity log**  
Watch the log. The model chooses tests. The simulator scores them.  
查看活动日志。模型选择测试，仿真器计算分数。

**00:03:04 · Completed mission**  
This mission saved fifteen steps in a separate case.  
本次任务的 15 个步骤保存在独立案例中。


<a id="step-07"></a>
## 00:03:07  Compare before adopting  /  先验证，再采纳

**00:03:07 · Matched trials**  
On this S-bend, the original finished sixteen of twenty-four trials. Tracking finished all twenty-four.  
在这条 S 弯上，原方案完成 16/24 次，跟踪方案完成 24/24 次。

**00:03:14 · Pose blackout**  
Remove position updates, though, and both fail every time.  
一旦失去位置更新，两种方案每次都失败。

**00:03:18 · Fleet Brain**  
Open Fleet Brain. Each vehicle has its own baseline.  
打开 Fleet Brain。每辆车都有自己的基准。

**00:03:22 · Check each recipient**  
Did the same change help all three vehicles?  
同一项修改，三辆车都能受益吗？

**00:03:26 · One change, three outcomes**  
Atlas B adopted it. Atlas D did worse. Delta C was incompatible, so it never ran a trial.  
Atlas B 采纳，Atlas D 退步。Delta C 不兼容，未试跑。

**00:03:33 · Runs**  
Open Runs to review each decision.  
进入 Runs，查看每项决策。

**00:03:36 · Export JSON**  
Choose Export JSON to save the report locally.  
点击 Export JSON，在本地保存报告。


<a id="step-08"></a>
## 00:03:39  Share a case and reopen  /  授权读取与重新打开

**00:03:40 · Choose the sample**  
In Projects, reopen the original demonstration case.  
在 Projects 重新打开初始演示案例。

**00:03:44 · Models and MCP**  
Open Models, then MCP. Keep the app running.  
进入 Models，再选 MCP。保持应用运行。

**00:03:47 · Create connector**  
Choose your host format. Click Create connector.  
选择主机配置格式，点击 Create connector。

**00:03:51 · Limit access**  
For this case, add only logs and telemetry access.  
仅为本案例额外勾选日志与遥测读取权限。

**00:03:55 · Create scoped connection**  
Create the scoped connection.  
创建限定范围的连接。

**00:03:57 · Keep configuration private**  
Copy the configuration into a trusted host and restart it.  
将配置复制到可信主机并重启主机，配置请保密。

**00:04:01 · Local client test**  
Our local test client discovered five tools.  
本地测试客户端发现了五个工具。

**00:04:04 · Inspect evidence**  
Inspect evidence returned the same three speed readings.  
inspect_evidence 返回了开头的三条速度读数。

**00:04:08 · Revoke access**  
Click Revoke and confirm to stop further reads.  
点击 Revoke 并确认，停止后续读取。

**00:04:12 · Reopen the mission**  
Restart the app. Under Projects, reopen the agent's S-bend case.  
重启应用，在 Projects 重新打开智能体的 S 弯案例。

**00:04:17 · Check saved work**  
All fifteen steps are still here.  
15 个步骤依然保留。

**00:04:19 · RoboGenesis AI**  
Your turn. Change one setting, then check what you gained and what it cost.  
轮到你了。只改一个设置，看看收益和代价。

