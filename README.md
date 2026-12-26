# 新宿决战 · 夜幕 1.1

**[下载 Windows x64 免安装版](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.1.0/Nightfall-Win64.zip)**　·　[实机演示（30 秒）](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.1.0/Nightfall-Gameplay.mp4)　·　[Blender 角色库](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.1.0/Nightfall-Cast.blend)　·　[全部下载与校验值](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/tag/v1.1.0)

![Windows 客户端主菜单](docs/Nightfall-Title.png)

仓库包含原 Unity 工程和《新宿决战 · 夜幕》Windows 独立客户端。两者共用 `GameConfig.cs`、`ShinjukuEngine.cs` 和 `ShinjukuSession.cs`，支持十二连战、标准与辅助难度、关卡练习和双结局。Windows 版采用原创三维造型和独立渲染器，两种客户端分别保存设置与进度。

[操作指南](Desktop/Quickstart.txt)　·　[实测与修改记录](docs/validation.md)　·　[Unity 工程交接](交接文案.md)　·　[原创模型总览](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.1.0/Nightfall-Cast.png)

## 直接游玩

完整解压 `Nightfall-Win64.zip`，双击 `Nightfall.exe`。程序和 `raylib.dll` 必须在同一文件夹。适用于 Windows 10 / 11 x64，依赖 .NET Framework 4.8 和支持 OpenGL 3.3 的显卡驱动。游戏运行无需联网。操作表和关卡要点见 [Quickstart.txt](Desktop/Quickstart.txt)。

- 推荐初次游玩先尝试辅助模式。标准难度保留原项目数值。辅助模式将常规受伤减半，基础斩击和火矢伤害提高 50%，首战适应速度提高 50%。能量开销、剧情判定和关卡切换条件保持原样。
- 首战按空格跳过片头，出现提示就按 Shift。用 C 召唤伙伴，适应完成后再集中进攻。敌方生命接近 70% 和 40% 时，尽量留满能量按 Q 对抗领域。
- Esc 或 P 暂停。选关只进入练习。连战在每战入口自动保存，继续和重试会重新初始化该关，不保留战斗中途的坐标、生命或冷却时间。
- Windows 版按 G 打开角色图鉴，A / D 换人，拖动鼠标旋转，滚轮缩放，空格切换动作。F11 切换全屏。
- Windows 版的设置、存档、备份和日志在 `%LOCALAPPDATA%\ShinjukuNightfall`。Unity 使用自己的 PlayerPrefs，新增键为 `sj_checkpoint`、`sj_endings`、`sj_assist` 和 `sj_calm`。

## 改动重点

| 原先的问题 | 本版的处理 |
| --- | --- |
| 部分投射物在命中时触发过场，列表已被清空，调用方又按旧索引删除 | 核对索引与对象身份。增加多发弹道命中转场、事件重复消费和连续通关测试 |
| 144 Hz 渲染中 60 Hz 模拟未执行的帧会丢失短按 | 将按键边沿保留到下一次模拟，连跑多步时只触发一次。暂停、换关时清掉旧输入 |
| 后期失败回到首战，选关与连战混在一起 | 关卡入口存档、本战重试、练习隔离、两种结局记录、重新开始前确认 |
| 原菜单同时展示大量关卡，首次建场长时间无反馈 | 分离标题与练习页，分帧生成面部贴图，显示加载进度。回到标题后保留静态场景，清理动态弹道 |
| 高频特效重复分配，临时闪电销毁共享材质 | 复用事件、活动对象集合、闪电材质和场景对象。缓存共享脸部材质，降低贴图准备时的临时内存 |
| 第 11 战高空目标难以跟踪，选关重置路径不一致 | 两种视角适配空中目标，增加后期锁定标记，统一关卡入口和重试流程 |
| 原始模型以单一精度绘制 | 保留近景原网格，导入时按部件生成远景网格，跳过脸部、眼部及发光材质。按屏幕占比切换 |
| 构建路径写死、旧说明使用过期分支、构建会重建主场景 | 采用项目相对路径，支持明确的输出目录。默认构建已保存场景。测试全部重新编译 |

## 复现构建

在 Windows PowerShell 5.1 或 PowerShell 7 中，从项目根目录运行。所列输出均位于项目内，除非指定 `-Out`。脚本不会更改系统执行策略。

### Windows 客户端

```powershell
.\Tools\Test.ps1
.\Tools\BuildDesktop.ps1
.\Tools\TestDesktop.ps1
```

- 使用 Windows 的 .NET Framework 编译器，以 C# 5 编译。首次构建会从 [raylib 5.5 官方发行页](https://github.com/raysan5/raylib/releases/tag/5.5) 下载 Windows x64 库并校验压缩包和 DLL。离线构建可用 `-Raylib` 指定免安装包中的 `raylib.dll`。
- 成品写入 `Builds\Desktop`。资源嵌入程序，只有渲染库作为外部 DLL。每轮构建默认从源码跑测试，可以显式加 `-SkipTests`。
- `TestDesktop.ps1` 会在隐藏窗口中使用真实图形设备执行检查，使用隔离的测试存档，日志与截图写进 `Logs`。它会验证菜单操作、全关卡进入、战败重试、视角切换、改键、读档、多个分辨率和全部原创模型。

### Unity 2022.3.62f2c1

用已激活的匹配编辑器打开当前目录，主场景为 `Assets/Scenes/ShinjukuMain.unity`。使用 Built-in 渲染管线和仓库指定的 Post Processing 3.4.0。首次打开可能需要联网恢复 Unity 包。菜单 `Shinjuku` 中的第二项构建 Windows x64，第一项是可选的重新生成主场景命令。

```powershell
.\Tools\BuildUnity.ps1 -Unity $env:UNITY_EDITOR -Capture
```

脚本可检测常见 Hub 安装目录。也可给 `-Unity` 传入 Unity.exe 的完整路径。默认输出 `Builds\Windows\新宿决战.exe`。命令行入口仍为 `Shinjuku.Editor.ShinjukuBuildTool.BuildWindowsCLI`，新增参数 `-shinjukuOutput`。选用 `-Capture` 会启动已构建的 Unity Player，以 D3D11 检查 1280×720 截图、日志、进程退出码和空白画面。单独检查全部关卡可用以下命令。

```powershell
$player = Get-ChildItem .\Builds\Windows -Filter '*.exe' | Where-Object Name -NotMatch 'UnityCrashHandler' | Select-Object -First 1
.\Tools\TestUnityPlayer.ps1 -Player $player.FullName -Rounds (0..12)
```

本次环境缺少已激活的 Unity 编辑器。运行脚本和编辑器脚本均已用匹配版本的程序集编译，分别检查了启用和关闭后处理的配置。Unity 实际导入、着色器构建、Windows Player 打包和 D3D11 画面仍需在已激活的编辑器中验证。当前可直接玩的程序使用独立渲染器。

### 模型与图鉴

```powershell
.\Tools\TestGeometry.ps1 -Blender $env:BLENDER_EXE
```

Blender 5.x 通过 `Tools/audit_models.py` 读取 54 个原始 FBX，输出 `Logs/models.csv`。C# 检查器再对按 UV 与法线拆分的角色网格运行实际减面算法。这个过程不覆盖原始文件。原项目的模型生成脚本也已改用相对路径。重新生成原始 FBX 会覆盖对应源模型，请仅在确有需要时执行。

Unity 版在 [模型导入回调](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AssetPostprocessor.OnPostprocessModel.html) 中处理刚性角色部件，远景网格由 `CharacterLodImporter.cs` 与 `ReduceGeometry.cs` 生成。序列化和渲染逻辑在 `ProceduralMeshes.cs` 中衔接。没有合适的简化网格时保留原网格。

Windows 原创模型由 `Desktop/Costume.cs`、`Ornaments.cs`、`Pose.cs` 生成和驱动。另附的 `Nightfall-Cast.blend` 是编辑用的静态装配场景，保留部件局部原点、材质和父子关系。动作运行时计算，未在 Blender 文件中烘焙。修改 Blender 文件不会自动更新游戏。

### 深度验收与导出

```powershell
.\Tools\BuildDesktop.ps1 -Validation -Out .\Builds\Validation
$player = '.\Builds\Validation\Nightfall.exe'
foreach ($route in 'run','runwait','runeasy','runeasywait') {
    .\Tools\TestDesktop.ps1 -Player $player -Check $route
}
.\Tools\TestDesktop.ps1 -Player $player -Check models
```

四条路径从第一战正常初始化，以移动、技能、瞄准和审判选项推进。每两次 60 Hz 模拟绘制一帧，结束后重新读取存档并检查对应结局。输入由测试驱动器提供，测试不改写生命和战斗阶段。`models` 会输出 `costumes.bin`。以实际输出路径替换下列变量即可复现图鉴工程。

```powershell
$bin = Get-ChildItem .\Logs -Recurse -Filter costumes.bin | Sort-Object LastWriteTime -Descending | Select-Object -First 1
& $env:BLENDER_EXE -b --factory-startup --python-exit-code 1 -P .\Tools\costume_scene.py -- $bin.FullName .\Builds\Nightfall-Cast.blend
```

验证构建另支持 `-Check reel`，可录制 1280×720、30 帧每秒的 RGBA 原始帧和 44.1 kHz 单声道 S16 效果音轨，约占 3.4 GB。常规发行构建不包含通关驱动或原始帧、网格导出代码。

## 文件与素材

- [依赖与字体说明](Desktop/Fonts/README.md) 列出依赖版本、来源、字体子集的生成方法与许可。
- 配乐 `night_menu.ogg` 和 `night_arena.ogg` 由 Sound 生成，桌面客户端使用程序化动作音效。Windows 免安装包未包含原 Unity 角色模型或旧版 MP3。
- 源码测试会重新编译到 `Builds/Tests`，无需运行历史版本中提交的测试 EXE。
