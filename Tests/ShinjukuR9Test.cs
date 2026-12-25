// Standalone strict C# 5.0 headless simulation tests for Round 9:
// Awakened Yuji & Aoi Todo (Hardcore 1B: 2.5s Boogie Woogie Revised, Feint Clap,
// Reactive Cursed Rock Projectile Swap, Sukuna 4-Swap Adaptation & Ch. 261 Yujo Teaser Outro)
using System;
using WarGod.Core;

public class ShinjukuR9Test
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT FAILED: " + msg);
    }

    public static void Main()
    {
        try { RunAll(); }
        catch (Exception ex) { Console.WriteLine("FAIL: " + ex.Message); Environment.Exit(1); }
    }

    private static void RunAll()
    {
        Console.WriteLine("=== 1. Round 9 Intro & Hardcore 2.5s Boogie Woogie 4-Cycle (Dual/Sukuna/Feint/Rock) ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.blackFlashChanceOverride = 0f;
            se.StartTodoYujiPreview();
            for (int i = 0; i < 200; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.TodoYujiBattle) break; }
            Assert(se.phase == ShinjukuPhase.TodoYujiBattle && se.yujiAlive && se.todoAlive, "Entered Round 9 battle");

            // Freeze melee & scissors so we test swaps cleanly
            se.yujiAtkCd = 999f; se.yujiScissorCd = 999f; se.todoAtkCd = 999f;
            se.yujiX = -4f; se.yujiZ = -8f; se.todoX = 6f; se.todoZ = -10f;

            // Swap 1 (Kind 0): Dual Flank Swap (Yuji <-> Todo) — check right as swap fires!
            se.todoSwapCd = 0f; se.todoSwapCycle = 0;
            bool sawDualSwap = false;
            float prevYx = se.yujiX, prevTx = se.todoX;
            for (int i = 0; i < 30; i++)
            {
                float beforeYx = se.yujiX, beforeTx = se.todoX;
                se.Update(1f / 60f, new ShinjukuInput(), 0f);
                var evs = se.DrainEvents();
                if (evs != null)
                    for (int k = 0; k < evs.Count; k++)
                        if (evs[k].type == "todo_swap_exec")
                        {
                            sawDualSwap = Math.Abs(se.yujiX - beforeTx) < 1.2f && Math.Abs(se.todoX - beforeYx) < 1.2f;
                            prevYx = se.yujiX; prevTx = se.todoX;
                        }
            }
            Assert(sawDualSwap && se.todoSwapCount == 1, "Kind 0 swapped Yuji & Todo positions");

            // Swap 2 (Kind 1): Hardcore Sukuna Teleport to Yuji's Black Flash Face!
            se.sukunaX = 0f; se.sukunaZ = 14f;
            se.todoSwapCd = 0f; se.todoSwapCycle = 1;
            for (int i = 0; i < 30; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            float dSy = (float)Math.Sqrt((se.sukunaX - se.yujiX) * (se.sukunaX - se.yujiX) + (se.sukunaZ - se.yujiZ) * (se.sukunaZ - se.yujiZ));
            Assert(se.todoSwapCount == 2 && dSy < 5.0f, "Kind 1 teleported Sukuna right in front of Yuji: dist=" + dSy);

            // Swap 3 (Kind 2): Ch. 260 Feint Clap — ZERO teleport jump on clap frame!
            se.todoSwapCd = 0f; se.todoSwapCycle = 2;
            bool sawFeint = false, noJump = false;
            for (int i = 0; i < 30; i++)
            {
                float bYx = se.yujiX, bTx = se.todoX;
                se.Update(1f / 60f, new ShinjukuInput(), 0f);
                var evs = se.DrainEvents();
                if (evs != null)
                    for (int k = 0; k < evs.Count; k++)
                        if (evs[k].type == "todo_feint_clap")
                        {
                            sawFeint = true;
                            noJump = Math.Abs(se.yujiX - bYx) < 0.8f && Math.Abs(se.todoX - bTx) < 0.8f;
                        }
            }
            Assert(sawFeint && noJump && se.todoSwapCount == 3, "Kind 2 executed Ch. 260 Feint Clap without swapping");

            // Swap 4 (Kind 3): Cursed Rock Swap -> triggers Sukuna Adaptation (8s slower + 25% dmg vuln to Todo)!
            se.todoSwapCd = 0f; se.todoSwapCycle = 3;
            for (int i = 0; i < 30; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.sukunaAdaptedTodoT > 7.0f && se.todoSwapCount == 0,
                "4th swap triggered Sukuna adaptation (8s): " + se.sukunaAdaptedTodoT);
            float thp0 = se.todoHp;
            se.DamageTodo(1000f, "捌");
            Assert(Math.Abs((thp0 - se.todoHp) - 1250f) < 1f,
                "Adapted Sukuna dealt +25% bonus dmg to Todo: " + (thp0 - se.todoHp));
            Console.WriteLine("PASS: 4-cycle Boogie Woogie, Feint Clap & Sukuna Adaptation verified!");
        }

        Console.WriteLine("=== 2. Reactive Cursed Rock Projectile Swap & Ch. 261 Yujo Teaser Outro -> 9-Round Victory ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.blackFlashChanceOverride = 0f;
            se.StartTodoYujiPreview();
            for (int i = 0; i < 200; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.TodoYujiBattle) break; }
            se.yujiAtkCd = 999f; se.yujiScissorCd = 999f; se.todoAtkCd = 999f;
            se.todoSwapCd = 0.2f; se.todoSwapTeleT = 0f; se.sukunaAdaptedTodoT = 0f;

            // Fire slash close to Yuji -> Todo reactively swaps Yuji with Cursed Rock!
            ShinjukuSlash sl = new ShinjukuSlash();
            sl.id = 777; sl.type = "dismantle"; sl.x = se.yujiX; sl.y = 1.35f; sl.z = se.yujiZ + 2.0f;
            sl.vx = 0f; sl.vz = -10f; sl.r = 0.805f; sl.dmg = 160f; sl.life = 0.4f;
            se.slashes.Add(sl);
            float yhpBefore = se.yujiHp;
            bool sawDodge = false;
            se.Update(1f / 60f, new ShinjukuInput(), 0f);
            var evs = se.DrainEvents();
            if (evs != null)
                for (int k = 0; k < evs.Count; k++)
                    if (evs[k].type == "todo_projectile_dodge") sawDodge = true;
            Assert(sawDodge && Math.Abs(se.yujiHp - yhpBefore) < 0.1f, "Reactive Cursed Rock swap dodged incoming Dismantle!");

            // Finish Todo & bring Yuji low -> Ch. 261 Yujo Teaser Outro -> 9-Round Victory!
            se.DamageTodo(se.todoHp, "灶「开」");
            Assert(!se.todoAlive, "Todo defeated");
            se.DamageYuji(se.yujiHp, "灶「开」");
            Assert(se.phase == ShinjukuPhase.YujoTeaserOutro, "Triggered Ch. 261 Yujo Teaser Outro");
            bool sawReveal = false;
            for (int i = 0; i < 450; i++)
            {
                se.Update(1f / 60f, new ShinjukuInput(), 0f);
                var oe = se.DrainEvents();
                if (oe != null)
                    for (int k = 0; k < oe.Count; k++)
                        if (oe[k].type == "yujo_reveal") sawReveal = true;
            }
            Assert(sawReveal && se.phase == ShinjukuPhase.YujoBattle && se.r10Active,
                "Ch. 261 Yujo Teaser revealed silhouette & seamlessly entered Round 10 YujoBattle!");
            Console.WriteLine("PASS: Reactive Rock Dodge & Ch. 261 Yujo Teaser -> Round 10 verified!");
        }

        Console.WriteLine("\nALL R9 STANDALONE SIMULATION TESTS PASSED!");
    }
}
