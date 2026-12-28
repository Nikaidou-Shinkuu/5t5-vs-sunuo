import os
import re

REPO = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
CORE_DIR = os.path.join(REPO, "Assets", "Scripts", "Core")
SRC_FILE = os.path.join(CORE_DIR, "ShinjukuEngine.cs")

with open(SRC_FILE, "r", encoding="utf-8") as f:
    lines = f.readlines()

cls_idx = next(i for i, ln in enumerate(lines) if re.match(r"^\s*public\s+(?:partial\s+)?class\s+ShinjukuEngine\b", ln))
body_start = cls_idx
while "{" not in lines[body_start]:
    body_start += 1
body_start += 1


def count_braces(line):
    in_str = in_chr = esc = False
    opens = closes = i = 0
    n = len(line)
    while i < n:
        c = line[i]
        if esc:
            esc = False
        elif in_str:
            if c == "\\": esc = True
            elif c == '"': in_str = False
        elif in_chr:
            if c == "\\": esc = True
            elif c == "'": in_chr = False
        elif c == "/" and i + 1 < n and line[i + 1] == "/":
            break
        elif c == '"': in_str = True
        elif c == "'": in_chr = True
        elif c == "{": opens += 1
        elif c == "}": closes += 1
        i += 1
    return opens, closes


depth = 0
body_end = None
for i in range(body_start, len(lines)):
    o, cl = count_braces(lines[i])
    depth += o - cl
    if depth < 0:
        body_end = i
        break

members = []
i = body_start
pending_comment = None
depth = 0
while i < body_end:
    ln = lines[i]
    st = ln.strip()
    if depth == 0:
        if st == "" or st.startswith("//"):
            if pending_comment is None and st.startswith("//"):
                pending_comment = i
            elif st == "":
                pending_comment = None
            i += 1
            continue
        m = re.match(r"^\s*(?:public|private|internal|protected)\s+(?:static\s+)?(?:[\w<>\[\]]+\s+)?(\w+)\s*\(", ln)
        if m and not st.endswith(";"):
            start = pending_comment if pending_comment is not None else i
            pending_comment = None
            j = i
            saw_open = False
            d = 0
            while j < body_end:
                o, cl = count_braces(lines[j])
                if o > 0: saw_open = True
                d += o - cl
                j += 1
                if saw_open and d == 0:
                    break
            members.append((start, j, m.group(1)))
            i = j
            continue
        pending_comment = None
        i += 1
    else:
        o, cl = count_braces(ln)
        depth += o - cl
        i += 1

ROUTING = {
    "Sukuna": {
        "ComputeAimDir", "GainSukunaCe", "SukunaOutgoingMult", "UpdateSukuna",
        "UpdateShrine", "UpdateShikigami", "RollBlackFlash", "CanTriggerSukunaBlackFlash",
        "DamageActiveEnemy", "ApplySukunaBlackFlashBonus", "UpdateSlashes", "DetonateFuga",
        "DamageSukuna",
    },
    "R1ToR2": {
        "TriggerWorldSlash", "EnterBattleDirectlyForTest", "StartKashimoGauntletPreview",
        "DamageKashimo", "EnterKashimoRangedMode", "UpdateKashimo",
        "DamageGojo", "TriggerUnlimitedVoid", "TriggerPhase20", "TriggerPhase10",
        "UpdateGojo", "SpawnGojoOrb", "UpdateOrbs",
        "TriggerHollowPurpleBlast", "TriggerUnlimitedPurpleClimax",
    },
    "R3ToR4": {
        "ResetRound3State", "BeginYujiHigurumaIntro", "StartYujiHigurumaPreview", "SubmitTrialChoice",
        "ResetRound4State", "BeginYutaYujiIntro", "StartYutaYujiPreview",
        "DamageYuji", "DamageYuta", "DamageHiguruma",
        "UpdateYujiAndHiguruma", "UpdateYutaAndYuji",
        "DamageSukunaFromR3", "DamageSukunaFromR4",
    },
    "R5ToR8": {
        "ResetRound5And6State", "BeginMakiAmbush", "BeginKusakabeIntro",
        "StartMakiPreview", "StartKusakabePreview",
        "DamageMaki", "UpdateMaki", "DamageKusakabe", "UpdateKusakabe", "DamageSukunaFromR56",
        "ResetRound7State", "ResetRound8State",
        "BeginMiguelLarueIntro", "StartMiguelLaruePreview",
        "BeginAwakenedYujiBattle", "StartAwakenedYujiPreview",
        "DamageMiguel", "DamageLarue", "CheckTriggerR7Finisher", "UpdateMiguelAndLarue", "DamageSukunaFromR7",
        "DamageChoso", "CheckTriggerFugaClimax", "UpdateAwakenedYujiAndChoso", "DamageSukunaFromR8",
    },
    "R9ToR10": {
        "ResetRound9State", "BeginTodoYujiIntro", "StartTodoYujiPreview",
        "DamageTodo", "CheckTriggerYujoOutro", "RegisterTodoSwap", "ExecuteTodoPendingSwap",
        "UpdateTodoAndYuji", "DamageSukunaFromR9",
        "ResetRound10State", "BeginYujoBattle", "StartYujoPreview",
        "DamageYujo", "TriggerYujoPurpleClimax", "UpdateYujoPurpleClimax",
        "TriggerYujoCollapse", "UpdateYujoCollapseOutro",
        "DamageSukunaFromR10", "UpdateYujoBattle",
    },
    "R11ToR12": {
        "ResetRound11And12State", "BeginRound11FromR10", "StartAngelPreview",
        "BeginRound12YujiDomain", "StartYujiDomainPreview",
        "UpdateAngelIntro", "DamageAngel", "TriggerAngelClimbStrike",
        "TriggerAngelClimbFinisher", "UpdateAngelClimbFinisher", "UpdateAngelBattle",
        "UpdateYujiDomainIntro", "EnterYujiDomainBattleNow",
        "TriggerNobaraResonanceCutscene", "UpdateNobaraResonanceCutscene",
        "TriggerCanonEndingOutro", "UpdateCanonEndingOutro",
        "TriggerIfEndingOutro", "UpdateIfEndingOutro",
        "DamageSukunaFromFinale", "UpdateYujiDomainBattle",
    },
}

HEADER_DESC = {
    "Sukuna": "Sukuna movement, CE economy, Malevolent Shrine, Ten Shadows Shikigami, Black Flash & Slashes/Fuga",
    "R1ToR2": "Round 1 (Satoru Gojo) & Round 2 (Hajime Kashimo / True-Form Heian Sukuna)",
    "R3ToR4": "Round 3 (Yuji Itadori & Hiromi Higuruma) & Round 4 (Yuta Okkotsu & Yuji)",
    "R5ToR8": "Rounds 5-8 (Maki Zenin, Atsuya Kusakabe, Miguel & Larue, Awakened Yuji & Choso)",
    "R9ToR10": "Round 9 (Aoi Todo & Awakened Yuji) & Round 10 (Yuta-in-Gojo / Yujo)",
    "R11ToR12": "Round 11 (Hana Kurusu / Angel) & Round 12 (Yuji Domain, Nobara Resonance & Dual Endings)",
}

m2b = {nm: b for b, nms in ROUTING.items() for nm in nms}
buckets = {b: [] for b in ROUTING}
mask = [False] * len(lines)
for s, e, nm in members:
    b = m2b.get(nm)
    if b:
        buckets[b].append("".join(lines[s:e]))
        for k in range(s, e):
            mask[k] = True

main_out, blanks = [], 0
for idx, ln in enumerate(lines):
    if mask[idx]:
        continue
    if idx == cls_idx:
        ln = ln.replace("public class ShinjukuEngine", "public partial class ShinjukuEngine", 1)
    if ln.strip() == "":
        blanks += 1
        if blanks <= 2:
            main_out.append(ln)
    else:
        blanks = 0
        main_out.append(ln)

with open(SRC_FILE, "w", encoding="utf-8") as f:
    f.writelines(main_out)

for b, chunks in buckets.items():
    out_path = os.path.join(CORE_DIR, f"ShinjukuEngine.{b}.cs")
    with open(out_path, "w", encoding="utf-8") as f:
        f.write(
            f"// Pure C# 5.0 partial module of ShinjukuEngine: {HEADER_DESC[b]}.\n"
            f"// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.\n"
            f"using System;\nusing System.Collections.Generic;\n\n"
            f"namespace WarGod.Core\n{{\n    public partial class ShinjukuEngine\n    {{\n"
            + "\n".join(chunks)
            + "\n    }\n}\n"
        )
print("Split complete! Generated 6 partial files + updated ShinjukuEngine.cs.")
