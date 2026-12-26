using System;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;
namespace Night
{
    sealed partial class Game
    {
        void Bar(float x, float y, float w, float h, float ratio, int color, float lag = -1)
        {
            ui.Rect(x - 2, y - 2, w + 4, h + 4, new Col(0x060913, 231));
            ui.Rect(x, y, w, h, new Col(0x313446, 214));
            if (lag > ratio)
                ui.Rect(x, y, w * F.Sat(lag), h, 0xe8c18e);
            ui.Rect(x, y, w * F.Sat(ratio), h, color);
            ui.Rect(x, y, w * F.Sat(ratio), Math.Max(.9f, h * .18f), new Col(0xffffff, 75));
        }
        void Skill(float x, string name, string key, float cd, float max, string hint, bool blocked = false)
        {
            float y = 617;
            bool ready = cd <= .01f && !blocked;
            int accent = ready ? Sun : 0x838a9e;
            ui.SlashBox(x, y, 129, 75, 6, new Col(0x080c18, 223));
            ui.Rect(x + 6, y, 117, 2, ready ? 0xefb575 : 0x53586d);
            if (cd > .01f)
                ui.Rect(x + 6, y, 117 * F.Sat(1 - cd / max), 2, Aqua);
            ui.SlashBox(x + 13, y + 13, 39, 22, 3, ready ? Cream : 0x51586e);
            ui.Fit(x + 32, y + 23, key, 13, 34, 0x141421, 1);
            ui.Text(x + 88, y + 22, name, 16, ready ? 0xfff7e8 : Muted, 1);
            ui.Fit(x + 64, y + 53, cd > .01f ? (Math.Ceiling(cd * 10f) * .1).ToString("0.0") + " 秒" : hint, 14, 110, accent, 1);
        }
        void Skills()
        {
            float x = 105;
            bool blocked = e.shrineActive || e.fugaChargeT > 0;
            Skill(x, "斩击", "左键", e.cdDismantle, .28f, blocked ? "封印中" : "能量 +25", blocked);
            Skill(x + 134, "重击", "右键", e.cdCleave, .55f, blocked ? "封印中" : "近战 +25", blocked);
            bool fireSeal = e.hwbActive || e.confiscatedT > 0 && e.confiscatedSkill == 1;
            Skill(x + 268, "火矢", opt.Name(Key.Fire), e.cdFuga, 9, fireSeal ? "封印中" : "能量 -100", fireSeal || e.sukunaCe < 100);
            Skill(x + 402, "领域", opt.Name(Key.Field), e.cdDomain, 22, e.shrineDisabled ? "暴击解锁" : e.shrineActive ? "维持中" : "需满能量",
                e.shrineDisabled || e.sukunaCe < 1000);
            if (round <= 1 && !e.tenShadowsDestroyed)
                Skill(x + 536, "召唤", opt.Name(Key.Summon), e.cdTenShadows, 14, e.mahoAlive ? "已召唤" : "破解护盾", e.mahoAlive && e.agitoAlive);
            else
            {
                bool seal = e.hwbActive || e.confiscatedSkill == 2 && e.confiscatedT > 0;
                Skill(x + 536, "蓄力斩", opt.Name(Key.Slash), e.cdWorldSlashZ, 10, !e.heianForm ? "变身解锁" : seal ? "封印中" : "能量 -200",
                    !e.heianForm || seal || e.sukunaCe < 200);
            }
            Skill(x + 670, "治疗", opt.Name(Key.Recover), e.cdRct, 12, "能量 -300", e.sukunaCe < 300 || e.finaleLocked1Pct);
            if (round == 4 || round == 10 || round == 12)
                Skill(x + 804, "结印", opt.Name(Key.Shield), e.cdHwb, round == 12 ? 6 : 7.5f, e.r12HwbShattered ? "已破碎" : "抵御领域", e.r12HwbShattered);
            else
                Skill(x + 804, "锁定", opt.Name(Key.Lock), 0, 1, e.lockOn ? "已锁定" : "自由瞄准");
            Skill(x + 938, "闪避", opt.Name(Key.Dodge), e.cdDash, .65f, e.megumiTrapT > 0 ? "禁锢中" : "方向 + 闪避", e.megumiTrapT > 0);
        }
        void Vitals()
        {
            ui.Fade(-ui.ox / ui.scale, -ui.oy / ui.scale, ui.width / ui.scale, 176 + ui.oy / ui.scale, new Col(0x070a16, 225), new Col(0x070a16, 0), true);
            ui.Fade(-ui.ox / ui.scale, 529, ui.width / ui.scale, 191 + ui.oy / ui.scale, new Col(0x070a16, 0), new Col(0x070a16, 225), true);
            Seal(58, 54, 17, Sun);
            ui.Text(89, 33, e.heianForm ? "夜行   /   觉醒" : "夜行", 18, Cream, 0, 1);
            ui.Text(393, 33, Math.Ceiling(e.sukunaHp) + " / " + (int)e.sukunaMaxHp, 15, Cream, 2);
            Bar(88, 52, 305, 12, e.sukunaHp / e.sukunaMaxHp, e.sukunaHp / e.sukunaMaxHp < .25f ? 0xef423b : 0xe7684c, e.sukunaHpLag / e.sukunaMaxHp);
            Bar(88, 73, 305, 8, e.sukunaCe / 1000, 0x42bfd8, e.sukunaCeLag / 1000);
            ui.Text(89, 99, "能量    " + (int)Math.Floor(e.sukunaCe) + " / 1000", 13, 0xa8edf4);
            ui.Text(392, 99, e.assistMode ? "辅助模式" : "标准模式", 13, Muted, 2);
            int j = 0;
            for (int i = 0; i < count; i++)
            {
                Actor a = actors[i];
                if (a.ally || a.max <= 0)
                    continue;
                float y = 31 + j * 47;
                bool lockedEnemy = e.lockOn && a.focus;
                ui.Rect(879, y - 14, 362, 43, new Col(0x080b15, 137));
                if (lockedEnemy)
                    ui.Diamond(896, y, 5, Sun);
                ui.Text(910, y, Suit.All[(int)a.role].Name, 16, a.focus ? Cream : Muted);
                ui.Text(1228, y, Math.Ceiling(a.hp) + " / " + (int)a.max, 14, Cream, 2);
                Bar(895, y + 17, 333, 7, a.hp / a.max, a.focus ? 0xfcc180 : 0xbb6863);
                ++j;
            }
            ui.Text(640, 32, (progress.Practice ? "练习" : "连战") + "   /   " + round.ToString("00") + "   /   12", 14, Sun, 1, 2);
            ui.Text(640, 62, Rounds[round - 1], 23, Cream, 1, 2);

            ui.Text(41, 692, "Esc 暂停", 12, Cream);
            ui.Text(1241, 692, opt.Name(Key.Camera) + " 视角", 12, Cream, 2);
            if (e.lockOn && ShinjukuRounds.IsBattle(e.phase) && !(e.phase == Phase.MakiBattle && e.makiStealthT > 0))
            {
                Vec p;
                bool visible = stage.Project(target + V.Up * 2.37f, out p);
                float x = (p.x - ui.ox) / ui.scale, y = (p.y - ui.oy) / ui.scale;
                if (visible && x > 18 && x < 1262 && y > 115 && y < 580)
                {
                    ui.Tri(x - 7, y - 5, x + 7, y - 5, x, y + 4, Sun);
                    ui.Text(x, y - 18, e.DistSukunaGojo().ToString("0.0") + " m", 13, Cream, 1);
                }
            }
            if (firstPerson || !e.lockOn)
            {
                ui.Arc(640, 360, 7, 1.5f, 0, 360, Cream);
                ui.Disc(640, 360, 1.5f, Sun);
            }
            if (e.mahoAlive)
            {
                ui.Text(90, 130, "护盾适应   " + (int)e.adaptProgress + "%", 14, Cream);
                Bar(90, 145, 185, 5, e.adaptProgress * .01f, Sun);
            }
            else if (e.kashimoActive && round == 2)
                ui.Text(90, 130, "电荷   " + e.lightningStacks + " / 5", 15, Sun);
            else if (e.r10Active)
                ui.Text(90, 130, "复制时限   " + Math.Ceiling(e.yujoCopyTimer) + " 秒", 15, Sun);
            else if (e.heianForm)
                ui.Text(90, 130, "输出   " + (int)(e.sukunaOutput * 100) + "%", 14, Sun);
            if (e.hwbActive)
            {
                ui.Text(90, 158, "结印   " + e.hwbT.ToString("0.0") + " 秒", 14, Aqua);
                Bar(90, 172, 185, 5, e.hwbDurability * .01f, Aqua);
            }
        }
        string Prompt()
        {
            string dodge = opt.Name(Key.Dodge);
            if (e.playerStunT > 0)
                return "过载    " + e.playerStunT.ToString("0.0") + " 秒后恢复";
            if (e.uvClashActive)
                return "领域对抗    " + opt.Name(Key.Field) + "    " + e.uvClashT.ToString("0.0") + " 秒";
            if (e.sukunaGrabbedT > 0)
                return dodge + "    挣脱抓取";
            if (e.angelLadderWarnT > 0 || e.angelLadderActiveT > 0)
            {
                float d = GameMath.Hypot(e.sukunaX - e.angelLadderX, e.sukunaZ - e.angelLadderZ);
                if (d > 5.4f)
                    return "进入金色内圈准备攀梯";
                if (e.angelLadderWarnT > .65f)
                    return "准备攀梯    " + (e.angelLadderWarnT - .65f).ToString("0.0") + " 秒";
                return dodge + "  或  右键    立即攀梯";
            }
            if (e.higuSwordTeleT > 0)
                return "离开突刺落点    " + dodge + " 闪避";
            if (e.r12FinalBfTeleT > 0)
                return "终极重拳    " + dodge + " 闪避";
            if (e.megumiTrapT > 0)
                return "影潭禁锢    " + e.megumiTrapT.ToString("0.0") + " 秒";
            if (e.r12ShadowWarnT > 0)
                return dodge + "    离开影潭";
            if (e.jacobChargeT > 0)
                return opt.Name(Key.Shield) + "   结印抵御光柱    " + e.jacobChargeT.ToString("0.0");
            if (e.yujoClashWarnT > 0)
                return "以满能量展开领域    " + opt.Name(Key.Field);
            if (e.yujoClashActiveT > 0)
                return "攻击结界   " + (int)e.yujoClashDmgAcc + " / 1400";
            if (e.yujoBurnoutT > 0)
                return "护盾熔断   " + e.yujoBurnoutT.ToString("0.0") + " 秒";
            if (e.todoSwapTeleT > 0)
                return "换位预警";
            if (e.makiIaiTeleT > 0 || e.yujiScissorTeleT > 0 || e.chosoBeamTeleT > 0 || e.yujiBeamTeleT > 0 || e.yutaBeamTeleT > 0)
                return "离开红色轨迹    " + dodge;
            if (e.paralyzeT > 0)
                return "麻痹    " + e.paralyzeT.ToString("0.0") + " 秒";
            if (e.kusaEveningMoonTeleT > 0)
                return "连续斩击    立即远离";
            if (e.worldSlashChantT > 0)
                return "蓄力中    " + e.worldSlashChantT.ToString("0.0") + " 秒";
            if (e.HasBarrier() && round == 1 && !e.mahoAlive)
                return opt.Name(Key.Summon) + "    召唤伙伴破解护盾";
            if (e.HasBarrier() && round == 10)
                return "远程攻击无效，靠近后用右键";
            if (e.phase == Phase.YujiDomainBattle && !e.hwbActive && !e.r12HwbShattered && e.cdHwb <= 0)
                return opt.Name(Key.Shield) + "    结印抵御持续伤害";
            if (e.sukunaHp / e.sukunaMaxHp < .4f && e.sukunaCe >= 300 && e.cdRct <= 0 && !e.finaleLocked1Pct)
                return opt.Name(Key.Recover) + "    治疗";
            if (e.shrineActive)
                return "领域展开    每秒消耗 150 能量";
            if (e.angelGroundedT > 0)
                return "目标破防    " + e.angelGroundedT.ToString("0.0") + " 秒";
            return "";
        }
        void Trial()
        {
            ui.Veil(new Col(0x0e0911, 212));
            Seal(640, 133, 24, Sun);
            ui.Text(640, 204, "限时审判", 38, Cream, 1, 6);
            ui.Text(640, 265, "选择答复    /    " + e.trialTimer.ToString("0.0") + " 秒后自动选择第一项", 18, Sun, 1);
            Bar(366, 304, 548, 5, e.trialTimer / 6, Hot);
            string[] choices = { "1    强硬回应     短时增伤 25%", "2    保持沉默     有机会避开处刑", "3    承认指控     接受处刑挑战" };
            for (int i = 0; i < 3; i++)
            {
                float y = 365 + 70 * i;
                bool over = ui.Over(367, y - 27, 546, 54);
                ui.SlashBox(367, y - 27, 546, 54, 8, over ? Hot : 0x343746);
                ui.Text(640, y - 1, choices[i], 19, Cream, 1);
                if (over && click)
                    e.SubmitTrialChoice(i);
            }
        }
        string SceneName()
        {
            switch (e.phase)
            {
                case Phase.WorldSlash:
                    return "断界";
                case Phase.HeianTransform:
                    return "觉醒";
                case Phase.HigurumaPassSword:
                    return "接力突刺";
                case Phase.KashimoWaffleFinisher:
                    return "雷鸣终止";
                case Phase.YutaWorldSlashFinisher:
                case Phase.KusakabeXSlashFinisher:
                    return "破阵";
                case Phase.MakiBlackFlashFinisher:
                    return "反击";
                case Phase.YujiReturnBlackFlash:
                    return "赤拳归来";
                case Phase.FugaFurnaceClimax:
                    return "焚城";
                case Phase.YujoTeaserOutro:
                    return "月蚀将至";
                case Phase.YujoPurpleClimax:
                    return "失控";
                case Phase.YujoCollapseOutro:
                    return "复制终止";
                case Phase.AngelClimbFinisher:
                    return "逆光";
                case Phase.NobaraResonanceCutscene:
                    return "共鸣   /   结印破碎";
                case Phase.CanonEndingOutro:
                    return "余烬";
                case Phase.IfEndingOutro:
                    return "破晓";
                case Phase.DeadlySentencing:
                    return e.higuExecSwordActive ? "处刑生效" : "处刑豁免";
                default:
                    return Rounds[round - 1];
            }
        }
        void BattleHud()
        {
            Phase p = e.phase;
            if (awaitingTrial)
            {
                Trial();
                return;
            }
            if (!ShinjukuRounds.IsBattle(p))
            {
                ui.Rect(-ui.ox / ui.scale, -ui.oy / ui.scale, ui.width / ui.scale, 48 + ui.oy / ui.scale, 0x070914);
                ui.Rect(-ui.ox / ui.scale, 608, ui.width / ui.scale, 112 + ui.oy / ui.scale, 0x070914);
                ui.Text(47, 23, (progress.Practice ? "练习" : "连战") + "     /     " + round.ToString("00") + "    " + Rounds[round - 1], 15, Sun);
                ui.Text(1234, 23, "Esc    暂停", 14, Cream, 2);
                if (p == Phase.OpeningDodge || p == Phase.MakiAmbush || p == Phase.HigurumaPassSword || p == Phase.OpeningCharge)
                {
                    bool dodge = p == Phase.OpeningDodge || p == Phase.MakiAmbush && e.phaseT >= .65f && e.phaseT <= 1.35f || p == Phase.HigurumaPassSword;
                    bool safe = p == Phase.OpeningDodge ? e.openingDodged : p == Phase.MakiAmbush ? e.makiAmbushDodged : e.passSwordDodged;
                    ui.SlashBox(445, 451, 390, 65, 12, new Col(safe ? 0x087d79 : dodge ? Hot : Panel, 230));
                    ui.Text(640, 482, safe ? "闪避成功" : dodge ? opt.Name(Key.Dodge) + "     立即闪避" : "准备闪避", 26, Cream, 1, 3);
                }
                string scene = SceneName();
                ui.Text(53, 658, scene, 26, Cream, 0, 3);
                bool skip = p == Phase.IntroBlack || p == Phase.IntroOrbit || p == Phase.YujiDomainIntro;
                if (skip || CanFastForward(p))
                    ui.Text(1228, 657, skip ? "空格    跳过" : "长按空格    加速", 16, Sun, 2);
                ui.Fit(640, 660, Tip(round), 16, 666, 0xc8c8d6, 1);
                return;
            }
            Vitals();
            Skills();
            fx.Numbers(ui, stage);
            if (e.worldSlashUnlocked)
            {
                ui.SlashBox(449, 474, 382, 52, 11, Hot);
                ui.Text(640, 499, "空格    /    释放终结技", 22, Cream, 1, 2);
                return;
            }
            string label = Prompt();
            if (label.Length > 0)
            {
                float w = F.Clamp(ui.Width(label, 18) + 50, 218, 700);
                ui.SlashBox(640 - w * .5f, 493, w, 39, 9, new Col(0x1c0f1b, 212));
                ui.Text(640, 511, label, 18, 0xffcb8c, 1);
            }
            if (chapterTime < 10 || toastTime > 0 || e.phase == Phase.FinaleLastStand)
            {
                string message = toastTime > 0 ? toast : e.phase == Phase.FinaleLastStand ? "最终对决    /    结印已破碎" : Tip(round);
                float width = F.Clamp(ui.Width(message, 15) + 42, 156, 1000);
                ui.Rect(640 - width * .5f, 572, width, 31, new Col(0x0b0d19, 183));
                ui.Fit(640, 586, message, 15, width - 18, Cream, 1);
            }
        }
    }
}
