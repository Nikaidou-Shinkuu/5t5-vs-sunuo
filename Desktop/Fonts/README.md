# 桌面客户端的外部依赖

字体文件是为了本游戏菜单与战斗文字生成的精简字库，储存在程序资源中，可在系统没有安装中文字体时使用。

| 用途 | 上游字体 | 随包文件与许可 |
| --- | --- | --- |
| 正文与数字 | [Noto Sans SC](https://github.com/google/fonts/tree/main/ofl/notosanssc) | Nightfall Sans，字重 550，见 [OFL-ui.txt](OFL-ui.txt) |
| 标题 | [Ma Shan Zheng](https://github.com/google/fonts/tree/main/ofl/mashanzheng) | Nightfall Ink，见 [OFL-brush.txt](OFL-brush.txt) |

更新文案时需要覆盖新增汉字。将上游 `NotoSansSC[wght].ttf` 与 `MaShanZheng-Regular.ttf` 分别存为临时目录中的 `ui.ttf` 与 `brush.ttf`，将相应的 OFL 文本存为 `OFL-ui.txt` 和 `OFL-brush.txt`。从工程根目录运行 `python Tools/pack_fonts.py <临时目录>`。需要 Python 和 fontTools。打包游戏使用已有子集，无需安装 Python。

[raylib 5.5](https://github.com/raysan5/raylib/releases/tag/5.5) 提供 Windows OpenGL 窗口、GPU 网格、输入、音频和纹理接口。C# 通过 `Desktop/Native.cs` 调用官方 64 位 MSVC16 动态库。构建脚本固定版本并检查压缩包和动态库的 SHA-256，许可见 [LICENSE-raylib.txt](../LICENSE-raylib.txt)。

桌面客户端没有使用 Unity Player、其他游戏的可执行文件、角色 FBX 或原仓库的背景音乐。
