# 咒术回战 · 新宿决战（Unity 3D 独立版）

> 一款基于 Unity 2022.3 LTS 制作的 Windows 3D Boss Rush 动作游戏。玩家将操控两面宿傩，从第 1 战「五条悟」一路打完整个新宿十二连战，直到第 12 战虎杖领域「神秘农家乐」、钉崎野蔷薇「共鸣」与双结局终幕；在 IF 结局后还会触发**隐藏彩蛋第 13 战：漫威宇宙联动（胖蜘蛛侠 vs 终极宿傩）**。

工程采用 **Unity 2022.3 LTS（Built-in 渲染管线 + Post Processing Stack v2）**、**Blender 5.x 程序化角色与道具管线**，以及 **纯 C# 5.0 零引擎依赖的战斗核心**，支持脱离 Unity 直接使用 `.NET Framework 4.0 csc.exe` 编译并运行无头回归测试。

---

## 快速试玩（Windows 免安装版）

前往 Release 页面下载已打包好的独立客户端：

- **Release 页面**：[新宿决战 · Unity 3D 独立版 1.6.0（`v1.6.0-unity`）](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/tag/v1.6.0-unity)
- **直接下载**：[ShinjukuShowdown-Unity-Win64.zip](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.6.0-unity/ShinjukuShowdown-Unity-Win64.zip)（约 59.02 MB，共 131 个文件，解压后约 139.42 MB）
- **完整性校验**：[SHA256SUMS.txt](https://github.com/Nikaidou-Shinkuu/5t5-vs-sunuo/releases/download/v1.6.0-unity/SHA256SUMS.txt)

### 运行说明

1. 完整解压压缩包，保持 `shinjuku-showdown/` 目录结构完整（需同时保留 `新宿决战.exe`、`UnityPlayer.dll`、`UnityCrashHandler64.exe`、`MonoBleedingEdge/` 与 `新宿决战_Data/`）。
2. 双击 `新宿决战.exe` 即可启动，**无需安装 Unity 编辑器或联网**。
3. 运行环境：Windows 10 / 11 x64（需支持 Direct3D 11）。程序未做商业代码签名，若系统弹出提示可自行核对 SHA-256 后运行。

---

## 新宿十二连战全关卡一览

游戏包含完整的 **12 连战标题主菜单**、**暂停菜单 12 关直跳**（含漫威联动彩蛋）以及 **标题直进彩蛋按钮**，各关卡机制如下：

| 关卡 | 对手 | 核心机制与演出亮点 |
| :--- | :--- | :--- |
| **第 1 战** | 五条悟 | 无下限、魔虚罗适应条、苍 / 赫 / 无量空处 / 落花之情、虚式·茈、空间斩 |
| **第 2 战** | 鹿紫云一 | 幻兽琥珀 180s、雷球与麻痹、「原身，启动！」、网格空间斩 |
| **第 3 战** | 虎杖悠仁 & 日车宽见 | 诛伏赐死法庭 3 选 1、处刑人之剑 80% 伤、随机没收技能 18s |
| **第 4 战** | 虎杖悠仁 & 乙骨忧太 + 里香 | 真赝相爱、`[X]` 弥虚葛笼、雅各布天梯、251 话世界斩 |
| **第 5 战** | 禅院真希 | 0.7s 释魂刀偷袭、弹反远程解、零咒力隐身、253 话黑闪 |
| **第 6 战** | 日下部笃也 | 新阴流简易领域自动拦截、断刀咒力刃、254 话 X 斩 |
| **第 7 战** | 米格尔 & 拉鲁 | 祈祷歌、硬核心抓 0.6s 僵直拉扯、256 话虎杖黑闪 |
| **第 8 战** | 觉醒虎杖 & 胀相 | 7 层黑闪、裁剪解、超新星 / 穿血 / 血盾、自动 258–259 话 99s 御厨子与究极灶开 |
| **第 9 战** | 觉醒虎杖 & 东堂葵 | 硬核 2.5s 不义游戏·改 4 循环（含假动作）、咒力石换位闪避、看穿 4 次反制、261 话无缝转场 |
| **第 10 战** | 乙骨忧太（骨条悟 / Yujo） | 硬核原著无下限、篮球缩壳领域对拼、35% 血狗卷录音机「别动」、未完全掌控虚式·茈与 12s 熔断、120s 复制时限衔接第 11 战 |
| **第 11 战** | 来栖华（天使）& 虎杖 & 东堂 | 高空悬停雅各布天梯、光柱内 `[Shift]` / `[RMB]` 踏碎石逆光攀梯破防 4.5s、15% 血 264 话逆光黑闪、东堂退场、宿傩四臂完整复原回满血蓝 |
| **第 12 战** | 虎杖领域「神秘农家乐」& 钉崎野蔷薇「共鸣」 | 故乡雪原过场（可 `[Space]` 跳过）、四手 `[X]` 弥虚葛笼、65% 血伏黑惠「十影影潭」、25% 血高专暗室 3D 实机切镜共鸣演出、双结局：原著真结局「诅咒之王的落幕」 / IF 隐藏结局「天上天下唯我独尊」 |
| **隐藏彩蛋 · 第 13 战** | 漫威联动：胖蜘蛛侠 vs 终极宿傩（Boss） | IF 结局自动触发，或由标题页 / 暂停菜单「漫威联动 (彩蛋)」直进。手机来电过场「我不行了，接下来靠你了」→ 新宿战场操作胖蜘蛛侠（`2,000 HP`）迎战 10 倍五条悟血量（`250,000 HP`、继承全部技能）的终极宿傩；详见下方技能表 |

### 隐藏彩蛋 · 第 13 战（漫威联动）技能与演出

- **入口**：通关第 12 战 IF 隐藏结局「天上天下唯我独尊」后自动进入，也可从标题主菜单或暂停菜单直接点选「漫威联动 (彩蛋)」。
- **`[LMB]` 红肠**：甩动红色巨大火腿肠近战攻击，每攻击 10 下自动发射一束白蜘蛛丝附着宿傩 3 秒。
- **`[RMB]` 蜘蛛丝**：发射蜘蛛丝减速宿傩并造成少量伤害。
- **`[E]` 砸口**：召唤一群喊着「砸口」的白袜浣熊冲向宿傩并造成伤害。
- **`[C]` 蚁人去哪里了**：定身宿傩 5 秒并持续造成伤害，5 秒后蚁人现身爆发并消失。
- **`[F]` MJ！**：召唤蜘蛛侠并肩作战 5 秒，期间主角持续恢复 50% 最大生命值。
- **`[Q]` 流逝凄惨庭（≤50% 血可释放）**：展开 10 秒「67 餐厅」结界，主角化身小丑，宿傩脸糊屎黄色物质陷入 30 秒中毒（每 `0.1s` 流失 `50` 生命）；领域内召唤汪汪警卫（人形狗头）与军装光头讲解师绕行攻击并射出白蜘蛛丝糊住敌人；可与宿傩领域对冲并消除伏魔御厨子；领域结束后永久封印宿傩的御厨子（黑闪亦无法恢复），并标出原因：「宿傩无法吃完67餐厅的所有食物，受到了惩罚」。
- **≤5% 血终结技**：主角高喊「宿傩的爸爸是宿建国！」，宿傩哭喊「我不跟你们玩了」并化为一滩紫色「宿坨」，彩蛋胜利。

---

## 核心战斗机制与操作按键

### 1000 点咒力条体系

- **生命与机动**：十影宿傩 `500 HP` / 原身宿傩 `1000 HP`（含 `1%/s` 被动回血）；移速与闪避 -30%。
- **咒力获取与消耗**（上限 `1000`）：
  - `[LMB]` 解 / `[RMB]` 捌：各回复 **`25`** 点咒力
  - `[E]` 灶「开」：消耗 `100` 点咒力
  - `[Z]` 世界斩：前摇 `2.0s`、消耗 `200` 点咒力、造成敌人生命上限 `10%` 伤害
  - `[F]` 反转术式：消耗 **`300`** 点咒力（不足 300 时拦截提示）
  - `[Q]` 伏魔御厨子：需**满 `1000`** 咒力开启，每秒扣 **`150`** 点（归零强制解除），且伏魔御厨子造成的伤害不会触发黑闪
  - **黑闪回蓝**：普通攻击触发黑闪直接回满 `1000` 咒力

### 操作按键

| 按键 | 功能说明 |
| :--- | :--- |
| `W` `A` `S` `D` / 方向键 | 移动 |
| 鼠标左键 (`LMB`) | 解（远程斩击，+25 咒力） |
| 鼠标右键 (`RMB`) | 捌（近身斩击，+25 咒力；第 11 战光柱内可触发踏碎石攀梯） |
| `Shift` | 闪避 / 冲刺（躲避必杀、挣脱束缚、第 11 战逆光攀梯） |
| `E` | 灶「开」（消耗 100 咒力） |
| `Q` | 伏魔御厨子（满 1000 咒力开启，每秒消耗 150 咒力，支持领域对拼） |
| `C` | 十影法 |
| `F` | 反转术式（消耗 300 咒力回血） |
| `Z` | 世界斩（原身解锁，2.0s 前摇，消耗 200 咒力，造成敌人生命上限 10% 伤害） |
| `X` | 弥虚葛笼（抵御领域必中效果；第 12 战四手维持期间上方两手仍可攻击） |
| `R` / `Space` | 释放空间斩（条件满足时）/ 跳过过场动画 |
| `1` / `2` / `3` | 第 3 战「诛伏赐死」法庭辩护选择 |
| `Tab` | 切换锁定目标 |
| `V` | 切换第一人称 / 第三人称视角 |
| `Esc` / `P` | 暂停菜单（含选关直跳、鼠标水平反转开关与返回标题） |

> **自定义键位与 Xbox / XInput 手柄适配（`v1.4.0-unity`）**：
> - 标题页「游戏设置 → 自定义键位 & 手柄」支持对 15 项核心移动/战斗动作一键重绑并自动解决冲突交换，技能栏按键提示随设备实时切换。
> - **Xbox / XInput 手柄即插即用**：左摇杆移动、右摇杆旋转视角（无需锁鼠标）、`RB/RT` 解/红肠、`LT/Y` 捌/蜘蛛丝、`B` 闪避/攀梯、`A` 空间斩/跳过、`LB` 灶开/砸口、`X` 反转术式/MJ、`十字↑` 御厨子/流逝凄惨庭、`十字←` 十影/蚁人、`十字→` 世界斩、`十字↓/L3` 弥虚葛笼、`R3` 锁定、`View` 切换视角、`Menu` 暂停。

### 动漫主机风视觉与全员骨骼蒙皮精模（`v1.5.0-unity`）

- **三渲二硬色阶 + 墨线描边（`WarGod/AnimeToon`）**：双阶硬色阶明暗断层、顶点 AO 褶皱加深、发丝与金属高光带、深色校服背光边缘轮廓光、面部法线柔化（防鼻子脸颊黑块）以及跨距离自适应屏幕像素级黑色墨线描边。
- **1024×1024 高清五官/咒纹/战衣贴图**：全员 15 张动漫人脸（虹膜径向纹理、双高光、笔锋睫毛、宿傩额头/脸颊咒纹、六眼与缝合线）及漫威联动蜂窝微织战衣面罩升级至 `1024×1024`。
- **Blender 5.3 高模细分雕刻 + 顶点 AO + 新宿废墟 2.0**：角色躯干与头部 Catmull-Clark 二级细分、四肢含密集肘膝变形环一级细分并烘焙曲率顶点 AO（单角色 4.5 万～6.6 万三角面，四手宿傩 10.5 万面）；战场全面升级为裸露扭曲钢筋断柱、御厨子斩裂镂空多层办公大厦、倾倒微光路灯残骸堆与破碎沥青弹坑环。
- **全员双段肘膝 `SkinnedMeshRenderer` + 外部 Humanoid FBX 热替换**：运行时为全员手臂与双腿构建平滑权重双骨蒙皮（`Arm → Forearm`、`Leg → Shin`），全部手持武器/拳套/红肠锁定至前臂手腕，奔跑屈膝、攻击屈肘挥砍、结印双臂内收自然衔接；将外部 VRoid / MMD / Sketchfab 的 Humanoid FBX 放入 `Assets/Resources/CustomModels/<角色ID>.fbx` 即可零代码自动热替换（详见 [CustomModels/README.md](Assets/Resources/CustomModels/README.md)）。

### 全链路性能与渲染优化（`v1.6.0-unity`）

- **离线高清贴图预烘焙 + 蒙皮瘦身 + 13 战按章懒加载**：编辑器构建期自动将全部 21 张 `1024×1024` / `512×512` 角色与漫威贴图预烘焙至 `Assets/Resources/Textures/BakedFaces/` 并以 `CompressedHQ`（BC7/DXT）+ `MipMap` + `isReadable = false` 导入（省去启动期 2000 万+ 像素绘制与约 80–90 MB 显存）；双骨蒙皮上传 GPU 后通过 `Mesh.UploadMeshData(true)` 释放重复 CPU 顶点缓冲；进入模式时仅优先加载第 1 战，第 2–13 战按章懒加载并在开场非战斗帧里静默预热。
- **硬件 GPU Instancing + 静态合批 + 零对象实例化车流**：`WarGod/AnimeToon` 全通道与新增 `WarGod/InstancedUnlit` 均开启 `#pragma multi_compile_instancing`，共享材质统一启用 `enableInstancing = true`；天台 58 座摩天楼、审判法庭柱阵与地面网格裂痕执行 `StaticBatchingUtility.Combine` 静态合批，天台 64 辆动态车流改由双批次 `Graphics.DrawMeshInstanced` 无 `GameObject` 直接绘制。
- **战斗零 GC 对象池 & uGUI 动态子画布隔离**：复用的 `_aliveIdsScratch` / `_deadIdsScratch` 集合与按类型分桶的法球/蛛丝对象池消除战斗循环每帧 GC 与 `lightning_orb` 材质泄漏；全屏闪光遮罩与 18 个高频 3D 飘字隔离至独立 `FlashOverlaySubCanvas` / `FloatTextSubCanvas` 子画布，零透明度全屏图元自动禁用以剔除 Overdraw。
- **音频压缩导入 & 四档画质深度联动**：BGM 通过 `AudioImporter` 配置为 `CompressedInMemory` Vorbis 与后台加载，`AudioGainFilter` 无增益时自动关闭以跳过 DSP 线程 C# 回调；`低 / 中 / 高 / 极致` 四档画质全面联动全局描边缩放（`_WarGodOutlineReduce`）、MSAA（`0/2/4/8`）、阴影级联（`0/0/2/4`）、粒子预算（`0.45x–1.25x`）与低画质角色实时投影开关。

### 讨伐战绩、最短用时与结局收集徽章（本地 JSON 存档）

- 本地存档保存于 `%USERPROFILE%\AppData\LocalLow\<CompanyName>\<ProductName>\shinjuku_records.json`（原子写入 UTF-8 JSON）。
- 自动记录全部 **13 战** 的讨伐次数与最短讨伐用时（`mm:ss.ff`）、**十二连战全程最佳总耗时**，以及三枚结局收集徽章：**原著真结局**（诅咒之王的落幕）、**IF 隐藏结局**（天上天下唯我独尊）与 **漫威彩蛋结局**（宿建国之威），并在标题页战绩卡片、13 战讨伐档案弹窗与战斗结算卡实时展示。

---

## 项目结构

```text
5t5-vs-sunuo/
├── .github/workflows/
│   └── headless-tests.yml                 # Windows csc.exe 自动跑全 9 套无头测试 CI
├── Assets/
│   ├── Editor/
│   │   ├── ShinjukuBuildTool.cs           # 主场景生成、资源预烘焙/TMP/Shader 注册与 Windows x64 打包工具
│   │   └── ShinjukuModelImportPostprocessor.cs # 自动处理角色 FBX 可读压缩、21 张人脸贴图离线预烘焙与音频 Vorbis 导入优化
│   ├── Resources/
│   │   ├── CustomModels/                  # 外部 Humanoid FBX 即插即用热替换目录（含 README.md）
│   │   ├── Models/                        # 70 个 Blender 导出高模与新宿废墟 2.0 建筑残骸 FBX
│   │   ├── Shaders/                       # WarGodAnimeToon / WarGodInstancedUnlit 硬件实例化与全部领域/特效 Shader
│   │   └── Textures/BakedFaces/           # 21 张离线预烘焙高清压缩人脸与漫威贴图（BC7/DXT）
│   ├── TextMesh Pro/                      # TMP 3.0.7 Essential Resources 与 SDF 着色器
│   └── Scripts/
│       ├── Core/                          # 纯 C# 5.0 战斗核心与战绩模型（零 UnityEngine 依赖）
│       │   ├── GameConfig.cs              # 全局数值配置
│       │   ├── ShinjukuEngine.cs          # 核心状态、Reset、阶段调度与物理工具
│       │   ├── ShinjukuEngine.Sukuna.cs   # 宿傩控制、咒力条、御厨子、十影法与灶开
│       │   ├── ShinjukuEngine.R1ToR2.cs   # 第 1 战五条悟 & 第 2 战鹿紫云一
│       │   ├── ShinjukuEngine.R3ToR4.cs   # 第 3 战虎杖&日车 & 第 4 战虎杖&乙骨
│       │   ├── ShinjukuEngine.R5ToR8.cs   # 第 5～8 战真希、日下部、米格尔&拉鲁、觉醒虎杖&胀相
│       │   ├── ShinjukuEngine.R9ToR10.cs  # 第 9 战东堂&虎杖 & 第 10 战骨条悟
│       │   ├── ShinjukuEngine.R11ToR12.cs # 第 11 战来栖华 & 第 12 战神秘农家乐与双结局
│       │   ├── ShinjukuEngine.Marvel.cs   # 隐藏彩蛋第 13 战漫威联动（胖蜘蛛侠 vs 25 万血终极宿傩）
│       │   └── ShinjukuRecords.cs         # 13 战最短用时、双结局+彩蛋徽章与无依赖 JSON 序列化核心
│       └── Runtime/
│           ├── AudioManager.cs            # 音频管理
│           ├── CustomHumanoidLoader.cs    # 外部 Humanoid / 标准骨骼 FBX 零代码即插即用热替换加载器
│           ├── KeybindManager.cs          # 全量键位收口、自定义改键、鼠标反转与 Xbox/XInput 手柄适配
│           ├── MarvelModels.cs            # 漫威联动 3D Rig、67 餐厅、手机道具与特效装配
│           ├── MarvelTextures.cs          # 漫威联动 1024×1024 程序化角色/餐厅贴图
│           ├── ProceduralMaterials.cs     # PBR / AnimeToon 三渲二材质工具、布料微织法线与全局 Shader 缓存
│           ├── ProceduralMeshes.cs        # 多材质槽自动挂载与双段肘膝 SkinnedMeshRenderer 蒙皮构建器
│           ├── ShinjukuController.cs      # 主控制器核心、生命周期、Keybind 驱动 Tick 与战绩追踪（+ Previews/Events/Visuals/Camera 共 5 个 partial 模块）
│           ├── ShinjukuFaceTextures.cs    # 15 张 1024×1024 高清赛璐璐动漫脸贴图
│           ├── ShinjukuModels.cs          # 核心/第 1 战 3D Rig 与新宿废墟 2.0 场景（+ R2ToR6 / R7ToR12 共 3 个 partial 模块）
│           ├── ShinjukuRecordStore.cs     # 本地 shinjuku_records.json 原子持久化存档
│           ├── ShinjukuStandaloneBootstrap.cs  # 独立启动引导、TMP 标题/战绩档案/改键设置弹窗与 CLI 截图入口
│           ├── ShinjukuUI.cs              # 全 TMP SDF 战斗 HUD、脏值比对零冗余分配优化与结算卡
│           ├── TmpFontHelper.cs           # 动态 Windows CJK/符号 TMP SDF 字体与共享描边材质工具
│           └── VfxManager.cs              # GPU 粒子与斩击弧/冲击环对象池特效管理
├── Packages/                              # Unity 包依赖配置（含 com.unity.textmeshpro@3.0.7）
├── ProjectSettings/                       # Unity 工程设置（含 6 条 XInput 手柄轴与 TMP 常驻 Shader）
├── Tests/                                 # 9 套无头 C# 5.0 回归测试（R1To4 / Ce / R56 / R78 / R9 / R10 / Finale / Marvel / Records）
├── Tools/                                 # Blender 5.x 角色雕刻与场景道具导出脚本（基于仓库相对路径）
└── 交接文案.md                            # 完整开发架构、数值规范与工程避坑清单
```

---

## 开发、测试与构建

### 环境要求

- **Unity**：`2022.3 LTS`（原开发环境 `2022.3.62f2`，Built-in 渲染管线 + Post Processing Stack v2）
- **.NET 编译工具**：Windows 自带 `.NET Framework 4.0` `csc.exe`（用于无头逻辑测试）
- **Blender**（可选）：`Blender 5.x`（仅在需要重新雕刻或导出 FBX 时使用）

> **零硬编码路径说明**：工程已移除所有本机盘符硬编码路径，开箱即用：
> - 打包输出目录优先级：CLI 参数 `-buildOutDir` > 环境变量 `SHINJUKU_BUILD_OUT` > 默认工程相对路径 `Builds/Win64`。
> - Blender 模型导出脚本（`Tools/char_sculpt_lib.py` 及 `Tools/generate_*_assets.py`）默认使用仓库相对路径，也可通过环境变量 `SHINJUKU_MODEL_OUT` 覆盖。

### 运行 9 套无头 C# 5.0 测试

核心逻辑 `Assets/Scripts/Core/ShinjukuEngine*.cs`（8 个 `partial class`）与战绩存档核心 `ShinjukuRecords.cs` 均严格遵循 **C# 5.0** 语法（禁用字符串插值 `$""`、`?.`、`=>` 表达式体成员），可脱离 Unity 直接编译并运行（GitHub Actions 亦会在每次 `push` / `pull_request` 自动校验）：

```powershell
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$core = Get-ChildItem "Assets\Scripts\Core\*.cs" | ForEach-Object { $_.FullName }
New-Item -ItemType Directory -Force -Path "Temp\headless_tests" | Out-Null
foreach ($t in (Get-ChildItem "Tests\Shinjuku*Test.cs" | Sort-Object Name)) {
    $exe = "Temp\headless_tests\$($t.BaseName).exe"
    & $csc /nologo /target:exe /out:$exe $t.FullName @core
    if ($LASTEXITCODE -ne 0) { throw "Compile failed: $($t.Name)" }
    & $exe
    if ($LASTEXITCODE -ne 0) { throw "Test failed: $($t.Name)" }
}
```

### 打包 Windows x64 `.exe`

- **Unity 编辑器菜单**：依次点击 `Shinjuku/1. 生成主场景 (ShinjukuMain.unity)` 和 `Shinjuku/2. 一键打包 Windows x64 (.exe)`。
- **命令行批处理打包**（PowerShell 5.1 建议使用 `Start-Process -PassThru` 并轮询 `$p.HasExited` 等待结束，勿用 `Start-Process -Wait`）：

```powershell
$UnityExe = "<Unity.exe>"
$ProjectPath = (Get-Location).Path
$OutDir = Join-Path $ProjectPath "Builds\Win64"
$LogPath = Join-Path $ProjectPath "Builds\Release\unity_build.log"
New-Item -ItemType Directory -Force -Path (Split-Path $LogPath) | Out-Null

$p = Start-Process -FilePath $UnityExe -ArgumentList @(
  "-batchmode", "-quit",
  "-projectPath", "`"$ProjectPath`"",
  "-executeMethod", "Shinjuku.Editor.ShinjukuBuildTool.BuildWindowsCLI",
  "-buildOutDir", "`"$OutDir`"",
  "-logFile", "`"$LogPath`""
) -PassThru
while (-not $p.HasExited) { Start-Sleep -Seconds 2 }
$p.Refresh()
if ($p.ExitCode -ne 0) { throw "Unity build failed: $($p.ExitCode)" }
```

### Blender 资产导出与实机 D3D11 截图参数

```powershell
# Blender 后台导出角色/道具 FBX
<blender.exe> --background --python Tools\<script>.py
```

启动 `新宿决战.exe` 时配合 `-screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile <run.log>`，可使用以下 CLI 参数进行自动化截图验收：

- `-captureTitle <png>`、`-testBattleCapture <png>`、`-testR3Capture <png>` .. `-testR12Capture <png>`
- `-testNobaraCutscene <png>`（钉崎野蔷薇暗室共鸣切镜）
- `-testMarvelPhone <png>`、`-testMarvelBattle <png>`、`-testMarvelUlt <png>`、`-testMarvelFinisher <png>`（漫威联动彩蛋 4 场景）
- `-testCastShow0 <png>`（Hero 5 人）、`-testCastShow1 <png>`（R3–R9 9 人）、`-testCastShow2 <png>`（来栖华 + 眼罩野蔷薇 + 黑泥宿傩）

更多关于材质粗糙度、Blender→Unity 坐标映射、Shader 裁剪避坑等细节，请查阅 [交接文案.md](./交接文案.md)。

---

## 说明

本项目为非商业同人学习与技术展示作品，无商业代码签名。《咒术回战》原作及相关角色知识产权归芥见下下及相关版权方所有。
