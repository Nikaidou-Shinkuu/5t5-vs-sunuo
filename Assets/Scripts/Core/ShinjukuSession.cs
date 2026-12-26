// Shared by the Unity player, the Windows player and the simulation tests. C# 5 / CLR 4.
using System;

namespace WarGod.Core
{
    public static class ShinjukuRounds
    {
        public const int Count = 12;
        private static readonly string[] Titles =
        {
            "五条悟", "鹿紫云一", "虎杖与日车", "乙骨与虎杖", "禅院真希", "日下部笃也",
            "米格尔与拉鲁", "虎杖与胀相", "东堂与虎杖", "骨条悟", "来栖华", "虎杖领域"
        };

        private static readonly string[] Tips =
        {
            "开场按 Shift 闪避。按 C 召唤式神，守住魔虚罗直到适应完成。",
            "留意电荷层数，横向闪避雷球。原身恢复后可以用 Z 吟唱世界斩。",
            "Tab 切换目标。审判时按 1、2、3 选择答复，侧闪躲开直刺。",
            "领域内按 X 结印，挡住天梯。靠近目标后用右键近战。",
            "偷袭提示出现时按 Shift。远距离攻击会被弹反，贴近后再出手。",
            "避开简易领域的拦截。趁断刀后的破绽用近战追击。",
            "按 Tab 转向拉鲁，留意拉扯预警，脱身后再蓄力。",
            "横向避开穿血，血盾消失后集中攻击。按 F 可以恢复生命。",
            "换位前先留住闪避，东堂可能佯攻。看穿节奏后反击。",
            "无下限生效时保留咒力，抓住术式熔断的间隙进攻。",
            "移动到光柱内，在落下前按 Shift 或鼠标右键攀梯反击。",
            "按 X 抵御领域，避开影潭。结印破碎后，专注闪避和近战。"
        };

        public static bool Valid(int n) { return n >= 1 && n <= Count; }
        public static string Name(int n) { return Titles[Valid(n) ? n - 1 : 0]; }
        public static string Tip(int n) { return Tips[Valid(n) ? n - 1 : 0]; }

        public static bool IsBattle(ShinjukuPhase phase)
        {
            switch (phase)
            {
                case ShinjukuPhase.Battle: case ShinjukuPhase.KashimoBattle:
                case ShinjukuPhase.YujiHigurumaBattle: case ShinjukuPhase.YutaYujiBattle:
                case ShinjukuPhase.MakiBattle: case ShinjukuPhase.KusakabeBattle:
                case ShinjukuPhase.MiguelLarueBattle: case ShinjukuPhase.AwakenedYujiBattle:
                case ShinjukuPhase.TodoYujiBattle: case ShinjukuPhase.YujoBattle:
                case ShinjukuPhase.AngelBattle: case ShinjukuPhase.YujiDomainBattle:
                case ShinjukuPhase.FinaleLastStand: return true;
                default: return false;
            }
        }

        // WorldSlash is also the prologue of the chapter 2 entry point.
        // On a result screen keep the last round, never infer it from a defeated actor.
        public static int Current(ShinjukuEngine e, int previous)
        {
            if (e.phase == ShinjukuPhase.Defeat || e.phase == ShinjukuPhase.Victory ||
                e.phase == ShinjukuPhase.WorldSlash) return Valid(previous) ? previous : 1;
            if (e.IsRound12Phase()) return 12;
            if (e.IsRound11Phase()) return 11;
            if (e.IsRound10Phase()) return 10;
            if (e.IsRound9Phase()) return 9;
            if (e.IsRound8Phase()) return 8;
            if (e.IsRound7Phase()) return 7;
            if (e.IsRound6Phase()) return 6;
            if (e.IsRound5Phase()) return 5;
            if (e.IsRound4Phase()) return 4;
            if (e.IsRound3Phase()) return 3;
            if (e.phase == ShinjukuPhase.KashimoIntro || e.phase == ShinjukuPhase.KashimoBattle ||
                e.phase == ShinjukuPhase.HeianTransform || e.phase == ShinjukuPhase.KashimoWaffleFinisher) return 2;
            return 1;
        }

        public static void Start(ShinjukuEngine e, int n)
        {
            switch (n)
            {
                case 1: e.Reset(); break;
                case 2: e.StartKashimoGauntletPreview(); break;
                case 3: e.StartYujiHigurumaPreview(); break;
                case 4: e.StartYutaYujiPreview(); break;
                case 5: e.StartMakiPreview(); break;
                case 6: e.StartKusakabePreview(); break;
                case 7: e.StartMiguelLaruePreview(); break;
                case 8: e.StartAwakenedYujiPreview(); break;
                case 9: e.StartTodoYujiPreview(); break;
                case 10: e.StartYujoPreview(); break;
                case 11: e.StartAngelPreview(); break;
                case 12: e.StartYujiDomainPreview(); break;
                default: throw new ArgumentOutOfRangeException("n");
            }
        }
    }

    // A save is a chapter entry point. Practice and CLI captures cannot replace it.
    public sealed class ShinjukuProgress
    {
        public int SavedRound { get; private set; }
        public int Endings { get; private set; }
        public int Round { get; private set; }
        public bool Practice { get; private set; }

        public ShinjukuProgress(int savedRound, int endings)
        {
            SavedRound = ShinjukuRounds.Valid(savedRound) ? savedRound : 0;
            Endings = endings >= 0 && endings <= 3 ? endings : 0;
            Round = 1;
        }

        public bool Begin(int round, bool practice)
        {
            if (!ShinjukuRounds.Valid(round)) throw new ArgumentOutOfRangeException("round");
            Practice = practice;
            Round = round;
            if (practice || SavedRound == Round) return false;
            SavedRound = Round;
            return true;
        }

        public bool Observe(ShinjukuEngine engine)
        {
            Round = ShinjukuRounds.Current(engine, Round);
            if (Practice) return false;
            int oldEndings = Endings;
            if (engine.phase == ShinjukuPhase.Victory && (engine.finaleEndingKind == 1 || engine.finaleEndingKind == 2))
                Endings |= engine.finaleEndingKind;
            if (oldEndings == Endings && SavedRound == Round) return false;
            SavedRound = Round;
            return true;
        }
    }

    // Render frames and the 60 Hz simulation do not have a one-to-one relationship.
    // Latch button edges until the first available tick. Hold movement across catch-up
    // ticks, but never reapply toggles or replay input from a previous chapter.
    public sealed class ShinjukuSteps
    {
        public const float Step = 1f / 60f;
        private const double SecondsPerTick = 1.0 / 60.0;
        private double elapsed;
        private int cleaveTicks;
        private readonly ShinjukuInput pending = new ShinjukuInput();

        public void Clear()
        {
            elapsed = 0;
            cleaveTicks = 0;
            ClearEdges();
        }

        private void ClearEdges()
        {
            pending.dash = pending.dismantle = pending.cleave = false;
            pending.fuga = pending.domain = pending.tenShadows = pending.rct = false;
            pending.lockOn = pending.worldSlash = pending.worldSlashZ = pending.hwb = pending.skipCutscene = false;
        }

        public void Queue(float dt, ShinjukuInput frame)
        {
            if (float.IsNaN(dt) || dt < 0f) return;
            elapsed += Math.Min(0.1, (double)dt);
            pending.fpsMode = frame.fpsMode;
            pending.left = frame.left; pending.right = frame.right;
            pending.up = frame.up; pending.down = frame.down;
            pending.dash |= frame.dash;
            pending.dismantle |= frame.dismantle;
            if (frame.cleave) cleaveTicks = 9;
            pending.fuga |= frame.fuga;
            pending.domain |= frame.domain;
            pending.tenShadows |= frame.tenShadows;
            pending.rct |= frame.rct;
            pending.lockOn |= frame.lockOn;
            pending.worldSlash |= frame.worldSlash;
            pending.worldSlashZ |= frame.worldSlashZ;
            pending.hwb |= frame.hwb;
            pending.skipCutscene |= frame.skipCutscene;
        }

        public bool Tick(ShinjukuEngine engine, ShinjukuInput held, float yaw)
        {
            if (elapsed + 1e-9 < SecondsPerTick) return false;
            elapsed -= SecondsPerTick;
            pending.dismantle |= held.dismantle;
            pending.dash |= held.dash;
            pending.cleave = cleaveTicks > 0;
            float prevCd = engine.cdCleave;
            ShinjukuPhase prevPhase = engine.phase;
            engine.Update(Step, pending, yaw);
            if (engine.cdCleave > prevCd + 0.1f || prevPhase != engine.phase) cleaveTicks = 0;
            else if (cleaveTicks > 0) --cleaveTicks;
            ClearEdges();
            return true;
        }
    }
}
