"""Rebuild the two OFL font subsets from local Google Fonts sources.
python Tools/pack_fonts.py folder-containing-ui.ttf-and-brush.ttf
Requires fonttools. See Desktop/Fonts for copyright notices and source links.
"""
from pathlib import Path
import sys
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

root = Path(__file__).resolve().parents[1]
dest = root / "Desktop" / "Fonts"
dest.mkdir(exist_ok=True)
folder = Path(sys.argv[1]).resolve()
strings = set(chr(i) for i in range(32, 127))
for path in list((root / "Desktop").glob("*.cs")) + list((root / "Assets/Scripts/Core").glob("Shinjuku*.cs")):
    strings.update(path.read_text(encoding="utf-8"))
strings.update("一二三四五六七八九十百〇第战胜败过场练习开始继续连战设置退出游戏返回重新再试本确认取消选择暂停十二连战新宿决战夜幕无尽挑战音量画面难度战斗操作记录存档选择设置低中高窗口全屏视角反转鼠标灵敏度关闭开启自动保存进度剧情标准简单静音帧率左右调整招式武器攻击防御闪避终章胜利结局达成已获得空格加载目标切换移动视角锁定剩余按下点按按住释放击败刺客武士来袭重创收尾蓄力护盾闪击回合适应完成威胁冷却完美对决血量生命恢复消耗危机预警距离米秒·×—…「」0123456789")

for source, title in [("ui","Nightfall Sans"), ("brush","Nightfall Ink")]:
    font = TTFont(folder / (source + ".ttf"))
    if "fvar" in font:
        instantiateVariableFont(font, {"wght": 550}, inplace=True, optimize=True)
    allowed = set(ord(c) for c in (strings if source == "ui" else "新宿决战夜幕终章胜败休止试炼境十二连斩")) & set(font.getBestCmap())
    options = subset.Options()
    options.name_IDs = ["*"]
    options.name_languages = ["*"]
    sub = subset.Subsetter(options=options)
    sub.populate(unicodes=allowed)
    sub.subset(font)
    for name in font["name"].names:
        if name.nameID in {1, 2, 3, 4, 6, 16, 17, 25}:
            label = "Regular" if name.nameID in (2, 17) else title.replace(" ","") if name.nameID in (6, 25) else title
            name.string = label.encode(name.getEncoding())
    font.save(dest / (source + ".ttf"))
    (dest / ("OFL-" + source + ".txt")).write_bytes((folder / ("OFL-" + source + ".txt")).read_bytes())
    print(title, len(allowed))
