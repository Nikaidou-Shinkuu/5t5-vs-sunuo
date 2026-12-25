// Standalone strict C# 5.0 headless simulation tests for Rounds 5 (Maki Zenin) & 6 (Atsuya Kusakabe).
using System;
using WarGod.Core;

public class ShinjukuR56Test
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT FAILED: " + msg);
    }

    public static void Main()
    {
        Console.WriteLine("=== 1. Round 4 -> Round 5 Transition & Maki 0.7s Heart-Stab Ambush ===");
        {
            // Verify Round 4 end flows directly into MakiAmbush
            ShinjukuEngine s4 = new ShinjukuEngine();
            s4.blackFlashChanceOverride = 0f;
            s4.StartYutaYujiPreview();
            for (int i = 0; i < 240; i++) { s4.Update(1f / 60f, new ShinjukuInput(), 0f); if (s4.phase == ShinjukuPhase.YutaYujiBattle) break; }
            s4.DamageYuta(ShinjukuEngine.YUTA_MAX_HP * 0.92f, "世界斩");
            for (int i = 0; i < 210; i++) s4.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(s4.phase == ShinjukuPhase.YutaYujiBattle && !s4.yutaAlive && s4.yujiAlive, "Ch. 251 finisher resumed vs Yuji");
            s4.DamageYuji(99999f, "解");
            Assert(s4.phase == ShinjukuPhase.MakiAmbush && s4.r5Active && s4.makiAlive, "Round 4 end triggered Round 5 Maki Ambush!");

            // Miss ambush -> -20% MaxHP (200) & sukunaHeartWound -> [F] heals only 25% (250)
            ShinjukuEngine sm = new ShinjukuEngine();
            sm.blackFlashChanceOverride = 0f;
            sm.StartMakiPreview();
            float hp0 = sm.sukunaHp;
            for (int i = 0; i < 170; i++) { sm.Update(1f / 60f, new ShinjukuInput(), 0f); if (sm.phase == ShinjukuPhase.MakiBattle) break; }
            Assert(sm.phase == ShinjukuPhase.MakiBattle && sm.sukunaHeartWound, "Missed ambush caused Heart Wound");
            Assert(Math.Abs((hp0 - sm.sukunaHp) - 200f) < 1f, "Missed ambush dealt 20% MaxHP (200): " + (hp0 - sm.sukunaHp));
            sm.sukunaHp = 250f;
            sm.Update(1f / 60f, new ShinjukuInput { rct = true }, 0f);
            Assert(Math.Abs(sm.sukunaHp - 500f) < 1f, "Heart Wound capped RCT [F] to 25% (250): " + sm.sukunaHp);

            // Dodge ambush inside 0.65..1.35s window -> 0 dmg, no Heart Wound, [F] heals full 50% (500)
            ShinjukuEngine sd = new ShinjukuEngine();
            sd.blackFlashChanceOverride = 0f;
            sd.StartMakiPreview();
            float dhp0 = sd.sukunaHp;
            for (int i = 0; i < 170; i++)
            {
                bool doDash = (sd.phaseT >= 0.72f && sd.phaseT <= 0.85f);
                sd.Update(1f / 60f, new ShinjukuInput { dash = doDash }, 0f);
                if (sd.phase == ShinjukuPhase.MakiBattle) break;
            }
            Assert(sd.makiAmbushDodged && !sd.sukunaHeartWound && Math.Abs(sd.sukunaHp - dhp0) < 0.5f, "Dodged ambush cleanly with 0 dmg & no Heart Wound");
            sd.sukunaHp = 250f;
            sd.Update(1f / 60f, new ShinjukuInput { rct = true }, 0f);
            Assert(Math.Abs(sd.sukunaHp - 750f) < 1f, "Undamaged heart kept full 50% RCT [F] (500): " + sd.sukunaHp);
            Console.WriteLine("PASS: R4->R5 Transition & Maki 0.7s Ambush verified!");
        }

        Console.WriteLine("=== 2. Maki Ranged Dismantle Parry (3rd hit), Air-Hop Stealth, BF Heal Heart & 253 Finisher ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.blackFlashChanceOverride = 0f;
            se.StartMakiPreview();
            for (int i = 0; i < 170; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.MakiBattle) break; }
            Assert(se.sukunaHeartWound, "Started with heart wound");
            se.makiAtkCd = 999f; se.makiIaiCd = 999f;

            // Fire 3 ranged Dismantles from > 6m -> 3rd is parried!
            se.sukunaX = 0f; se.sukunaZ = 12f;
            se.makiX = 0f; se.makiZ = 0f;
            se.makiBlitzCd = 999f;
            int parries = 0;
            float hpBefore = se.makiHp;
            for (int shot = 0; shot < 3; shot++)
            {
                se.cdDismantle = 0f;
                se.slashes.Clear();
                ShinjukuSlash sl = new ShinjukuSlash();
                sl.id = 900 + shot; sl.type = "dismantle";
                sl.x = se.makiX; sl.y = 1.35f; sl.z = se.makiZ + 0.5f;
                sl.vx = 0f; sl.vz = -10f; sl.r = 1.2f; sl.dmg = 200f; sl.life = 0.5f;
                se.slashes.Add(sl);
                se.Update(1f / 60f, new ShinjukuInput(), 0f);
                var evs = se.DrainEvents();
                if (evs != null)
                    for (int i = 0; i < evs.Count; i++)
                        if (evs[i].type == "maki_parry_dismantle") parries++;
            }
            Assert(parries == 1 && Math.Abs((hpBefore - se.makiHp) - 400f) < 1f,
                "3rd ranged Dismantle parried (2 hits landed = 400): parries=" + parries + " dmg=" + (hpBefore - se.makiHp));

            // Air-Hop stealth sets makiStealthT > 0
            se.makiBlitzCd = 0f;
            se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.makiStealthT > 0.3f, "Air-Hop activated zero-CE stealth window");

            // Black Flash clears Heart Wound!
            se.blackFlashChanceOverride = 1.0f;
            se.DamageMaki(100f, "解");
            Assert(!se.sukunaHeartWound, "Black Flash cured Heart Wound!");

            // Dropping Maki <= 15% triggers Ch. 253 Full-Power Black Flash Finisher -> Round 6 KusakabeIntro!
            se.blackFlashChanceOverride = 0f;
            se.DamageMaki(se.makiHp, "捌");
            Assert(se.phase == ShinjukuPhase.MakiBlackFlashFinisher, "Maki <= 15% triggered Ch. 253 BF Finisher");
            for (int i = 0; i < 210; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.phase == ShinjukuPhase.KusakabeIntro && se.r6Active && se.kusaAlive && !se.makiAlive,
                "Ch. 253 Finisher transitioned cleanly into Round 6 Kusakabe!");
            Console.WriteLine("PASS: Maki Parry, Stealth, BF Cure & Ch. 253 Finisher verified!");
        }

        Console.WriteLine("=== 3. Kusakabe Simple Domain Auto-Intercept, Shatter, Phase 2 Energy Blade & 254 X-Slash Victory ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.blackFlashChanceOverride = 0f;
            se.StartKusakabePreview();
            for (int i = 0; i < 210; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.KusakabeBattle) break; }
            Assert(se.phase == ShinjukuPhase.KusakabeBattle && se.kusaSimpleDomainActive, "Entered Kusakabe battle with Simple Domain active");

            // Auto-intercept stops Dismantle inside Simple Domain & puts Kusakabe into 0.8s recovery
            se.kusaInterceptCd = 0f; se.kusaInterceptRecoveryT = 0f; se.kusaEveningMoonCd = 999f;
            se.slashes.Clear();
            ShinjukuSlash sl = new ShinjukuSlash();
            sl.id = 999; sl.type = "dismantle"; sl.x = se.kusaX; sl.y = 1.35f; sl.z = se.kusaZ + 3f;
            sl.vx = 0f; sl.vz = -10f; sl.r = 1.2f; sl.dmg = 200f; sl.life = 0.5f;
            se.slashes.Add(sl);
            float khp0 = se.kusaHp;
            se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(Math.Abs(se.kusaHp - khp0) < 0.1f && se.kusaInterceptRecoveryT >= 0.75f, "Simple Domain auto-intercepted Dismantle & entered 0.8s recovery");

            // During recovery window, Dismantle hits with -40% Simple Domain reduction!
            se.DamageKusakabe(100f, "解");
            Assert(Math.Abs((khp0 - se.kusaHp) - 60f) < 0.5f, "Simple Domain reduced Dismantle by 40%: " + (khp0 - se.kusaHp));

            // Fuga shatters Simple Domain -> 3.5s stun & +30% vulnerability!
            se.DamageKusakabe(500f, "灶「开」");
            Assert(!se.kusaSimpleDomainActive && se.kusaDomainBrokenT >= 3.4f, "Fuga shattered Simple Domain for 3.5s stun");
            float khp1 = se.kusaHp;
            se.DamageKusakabe(100f, "解");
            Assert(Math.Abs((khp1 - se.kusaHp) - 130f) < 0.5f, "Broken Simple Domain applied +30% vuln: " + (khp1 - se.kusaHp));

            // 40% HP triggers Phase 2 Cursed Energy Blade!
            se.kusaHp = ShinjukuEngine.KUSAKABE_MAX_HP * 0.42f;
            se.DamageKusakabe(800f, "捌");
            Assert(se.kusaPhase2Blade, "40% HP switched Kusakabe to Phase 2 Energy Blade!");

            // <= 12% HP triggers Ch. 254 X-Slash Finisher -> transitions cleanly into Round 7 Miguel & Larue!
            se.DamageKusakabe(se.kusaHp, "解");
            Assert(se.phase == ShinjukuPhase.KusakabeXSlashFinisher, "Kusakabe <= 12% triggered Ch. 254 X-Slash Finisher");
            for (int i = 0; i < 210; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.phase == ShinjukuPhase.MiguelLarueIntro && se.r7Active && se.miguelAlive && se.larueAlive && !se.kusaAlive,
                "Ch. 254 X-Slash transitioned cleanly into Round 7 Miguel & Larue!");
            Console.WriteLine("PASS: Kusakabe Simple Domain, Shatter, Phase 2 & X-Slash -> R7 transition verified!");
        }

        Console.WriteLine("=== 4. Balance Update: HP -50%, Move/Dash -30%, Dismantle -20% Dmg / -30% Speed+Width+Range & Heian +1%/s Regen ===");
        {
            // Non-Heian Meguna: 500 HP, 80 dmg, 0.425s life, 32.2 speed, 0.805 radius, NO passive regen
            ShinjukuEngine sm = new ShinjukuEngine();
            sm.blackFlashChanceOverride = 0f;
            sm.EnterBattleDirectlyForTest();
            Assert(Math.Abs(sm.sukunaMaxHp - 500f) < 0.01f, "Meguna MaxHP should be 500 (-50%): " + sm.sukunaMaxHp);
            sm.sukunaHp = 250f;
            sm.gojoAtkCd = 999f; sm.gojoMeleeCd = 999f; sm.gojoBlinkCd = 999f;
            sm.Update(1f / 60f, new ShinjukuInput { dismantle = true }, 0f);
            Assert(sm.slashes.Count == 1, "Meguna cast Dismantle");
            Assert(Math.Abs(sm.slashes[0].dmg - 80f) < 0.01f, "Meguna Dismantle dmg should be 80 (-20%): " + sm.slashes[0].dmg);
            Assert(Math.Abs(sm.slashes[0].r - 0.805f) < 0.005f, "Dismantle radius should be 0.805 (-30%): " + sm.slashes[0].r);
            float slSpd = (float)Math.Sqrt(sm.slashes[0].vx * sm.slashes[0].vx + sm.slashes[0].vz * sm.slashes[0].vz);
            Assert(Math.Abs(slSpd - 32.2f) < 0.05f, "Dismantle speed should be 32.2 (-30%): " + slSpd);
            for (int i = 0; i < 60; i++) sm.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(Math.Abs(sm.sukunaHp - 250f) < 0.1f, "Non-Heian Meguna should NOT passively regen: " + sm.sukunaHp);

            // Heian Sukuna: 1000 HP, 160 dmg, expires before reaching 16m target, +1%/s (+10 HP) regen
            ShinjukuEngine sh = new ShinjukuEngine();
            sh.blackFlashChanceOverride = 0f;
            sh.StartKusakabePreview();
            for (int i = 0; i < 210; i++) { sh.Update(1f / 60f, new ShinjukuInput(), 0f); if (sh.phase == ShinjukuPhase.KusakabeBattle) break; }
            Assert(Math.Abs(sh.sukunaMaxHp - 1000f) < 0.01f, "Heian MaxHP should be 1000 (-50%): " + sh.sukunaMaxHp);
            sh.kusaAtkCd = 999f; sh.kusaEveningMoonCd = 999f; sh.kusaSimpleDomainActive = false; sh.kusaSimpleDomainCd = 999f;
            sh.sukunaX = 0f; sh.sukunaZ = 10f; sh.kusaX = 0f; sh.kusaZ = -6f; // 16m apart (> 13.685m nerfed range!)
            sh.sukunaHp = 500f;
            float khp0 = sh.kusaHp;
            sh.Update(1f / 60f, new ShinjukuInput { dismantle = true }, 0f);
            Assert(sh.slashes.Count == 1 && Math.Abs(sh.slashes[0].dmg - 160f) < 0.01f, "Heian Dismantle dmg should be 160 (2x * 80)");
            for (int i = 0; i < 59; i++) sh.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(Math.Abs(sh.kusaHp - khp0) < 0.1f, "Nerfed-range Dismantle (13.685m) should expire before reaching 16m enemy");
            Assert(Math.Abs((sh.sukunaHp - 500f) - 10f) < 0.6f, "Heian Sukuna should regen +1% MaxHP/sec (+10 HP): " + (sh.sukunaHp - 500f));
            Console.WriteLine("PASS: Full balance nerf (HP-50%, Speed-30%, Dismantle-30% range/width/speed) & Heian +1%/s regen verified!");
        }

        Console.WriteLine("\nALL R5 & R6 STANDALONE SIMULATION TESTS PASSED!");
    }
}
