using System;
using System.Collections.Generic;
using WarGod.Core;

public static class ShinjukuProjectileTest
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static ShinjukuEngine Start(int round)
    {
        var e = new ShinjukuEngine { blackFlashChanceOverride = 0 };
        ShinjukuRounds.Start(e, round);
        for (int i = 0; i < 1000 && !ShinjukuRounds.IsBattle(e.phase); i++)
            e.Update(ShinjukuSteps.Step, new ShinjukuInput { skipCutscene = true }, 0f);
        Check(ShinjukuRounds.IsBattle(e.phase), "Expected battle " + round);
        e.DrainEvents();
        return e;
    }

    static void Volley(ShinjukuEngine e, float x, float z, string projectile, ShinjukuPhase expected)
    {
        // The last projectile hits first, transitions into a finisher, and clears
        // the two remaining projectiles as well as itself.
        for (int i = 0; i < 3; ++i)
            e.slashes.Add(new ShinjukuSlash { id = 50+i, type = projectile, x=x, z=z, life=.5f, dmg=400f, r=1f });
        e.Update(ShinjukuSteps.Step, new ShinjukuInput(), 0f);
        Check(e.phase == expected, "Transition failed " + expected + " got " + e.phase);
        Check(e.slashes.Count == 0, "A projectile escaped into the finisher");
        var events = new List<ShinjukuEvent>();
        e.DrainEvents(events);
        Check(events.Count != 0, "No hit events");
        e.DrainEvents(events);
        Check(events.Count == 0 && e.DrainEvents() == null, "Repeated event");
    }

    public static void Main()
    {
        foreach (string projectile in new[] { "dismantle", "fuga_arrow" })
        {
            var e = Start(5);
            e.makiHp = ShinjukuEngine.MAKI_MAX_HP * ShinjukuEngine.MAKI_FINISHER_PCT + 2;
            Volley(e, e.makiX, e.makiZ, projectile, ShinjukuPhase.MakiBlackFlashFinisher);
            e = Start(6);
            e.kusaSimpleDomainActive = false;
            e.kusaSimpleDomainCd = 3;
            e.kusaHp = ShinjukuEngine.KUSAKABE_MAX_HP * ShinjukuEngine.KUSAKABE_FINISHER_PCT + 2;
            Volley(e, e.kusaX, e.kusaZ, projectile, ShinjukuPhase.KusakabeXSlashFinisher);
            e = Start(11);
            e.angelHp = ShinjukuEngine.ANGEL_MAX_HP * ShinjukuEngine.ANGEL_FINISHER_HP_PCT + 2;
            Volley(e, e.angelX, e.angelZ, projectile, ShinjukuPhase.AngelClimbFinisher);
            e = Start(12);
            e.yujiHp = ShinjukuEngine.R12_YUJI_MAX_HP * .25f + 2;
            Volley(e, e.yujiX, e.yujiZ, projectile, ShinjukuPhase.NobaraResonanceCutscene);
        }
        var normal = Start(6);
        normal.sukunaHp = 900;
        normal.sukunaInvulnT = 0;
        normal.DamageSukunaFromR56(100f, "test", false);
        Check(normal.sukunaHp == 800, "Original damage");
        normal.assistMode = true;
        normal.sukunaInvulnT = 0;
        normal.DamageSukunaFromR56(100f, "test", false);
        Check(normal.sukunaHp == 750, "Assist damage");
        Console.WriteLine("PASS simultaneous normal/charged projectiles, state changes, event reuse and difficulty");
    }
}
