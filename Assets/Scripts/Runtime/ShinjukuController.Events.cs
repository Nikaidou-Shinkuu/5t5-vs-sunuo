// Partial module of ShinjukuController: simulation event dispatch, lightning bolts & view pools.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WarGod.Core;

namespace WarGod.Runtime
{
    public partial class ShinjukuController : MonoBehaviour
    {
        private void ProcessEvents()
        {
            var evs = _engine.DrainEvents();
            if (evs == null) return;
            for (int i = 0; i < evs.Count; i++)
            {
                ShinjukuEvent ev = evs[i];
                if (ev.type == "sfx")
                {
                    _audio.PlaySfx(ev.text, ev.value > 0f ? ev.value : 1f);
                }
                else if (ev.type == "enter_ruins")
                {
                    if (_rooftopView != null) _rooftopView.root.SetActive(false);
                    if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
                    if (_gojoRig != null) _gojoRig.root.SetActive(true);
                    _camYaw = 0f; _camPitch = -0.10f;
                    _audio.PlayMusic("shinjuku_boss", false);
                    SetCursorLocked(true);
                }
                else if (ev.type == "opening_dodged" || ev.type == "opening_hit" || ev.type == "feedback"
                    || ev.type == "domain_clash_win" || ev.type == "uv_stun_hit" || ev.type == "adapt_complete"
                    || ev.type == "world_slash_unlocked")
                {
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "dismantle_cast")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 2.4f, 0xffffff, 0xffd0d8);
                }
                else if (ev.type == "cleave_hit")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, 0xff1e2d, 0xffffff);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value + 1.1f, 3.6f, 0xff1e2d, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2838, 28, 10f);
                }
                else if (ev.type == "building_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe4b8, 14, 7f);
                }
                else if (ev.type == "fuga_explode")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff6218, 64, 18f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y + 1.5f, ev.z), 0xffe680, 48, 14f);
                }
                else if (ev.type == "shrine_open")
                {
                    if (_shrineGo != null) _shrineGo.SetActive(true);
                    _vfx.EmitBurst(new Vector3(0f, 3.5f, 0f), 0xff1a24, 52, 16f);
                }
                else if (ev.type == "shrine_tick")
                {
                    float rx = UnityEngine.Random.Range(-10f, 10f);
                    float rz = UnityEngine.Random.Range(-10f, 10f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x + rx * 0.25f, UnityEngine.Random.Range(0.8f, 3.4f), ev.z + rz * 0.25f),
                        UnityEngine.Random.Range(0f, 6.28f), ev.value > 150f ? 4.4f : 3.2f, 0xff1a28, 0xffffff);
                }
                else if (ev.type == "shrine_close")
                {
                    if (_shrineGo != null) _shrineGo.SetActive(false);
                }
                else if (ev.type == "wheel_turn")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd848, 22, 8f);
                }
                else if (ev.type == "agito_lightning")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x58ecff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0x58ecff, 18, 9f);
                }
                else if (ev.type == "hollow_purple_blast")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xa832ff, 80, 22f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd8ff, 40, 15f);
                }
                else if (ev.type == "unlimited_purple_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xb030ff, 120, 32f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y + 4f, ev.z), 0xffffff, 80, 26f);
                }
                else if (ev.type == "rct_heal")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x48ffaa, 28, 7f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "+" + Mathf.RoundToInt(ev.value) + " 反转术式", new Color(0.35f, 1f, 0.65f), 24);
                }
                else if (ev.type == "gojo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.18f;
                        int fs = ev.value >= 200f ? 26 : 21;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "sukuna_dmg")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.28f, 0.34f), 22);
                }
                else if (ev.type == "infinity_block")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x58c8ff, 10, 5f);
                    if (_infTxtCd <= 0f)
                    {
                        _infTxtCd = 0.45f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "无下限 · 免疫", new Color(0.42f, 0.90f, 1f), 20);
                    }
                }
                else if (ev.type == "gojo_invuln_block")
                {
                    if (_invTxtCd <= 0f)
                    {
                        _invTxtCd = 0.50f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "无敌", new Color(0.86f, 0.56f, 1f), 20);
                    }
                }
                else if (ev.type == "gojo_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.14f, ev.z), 5.5f, 0x58c8ff, 0.50f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xc8ecff, 36, 12f);
                }
                else if (ev.type == "falling_blossom_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 4.5f, 0x62f0ff, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x8cf4ff, 32, 11f);
                    _ui.ShowToast("五条悟发动「落花之情」：免疫伏魔御厨子伤害！", 2.8f);
                }
                else if (ev.type == "falling_blossom_block")
                {
                    if (_fbTxtCd <= 0f)
                    {
                        _fbTxtCd = 0.45f;
                        _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef2ff, 12, 6f);
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "落花之情 · 免疫", new Color(0.55f, 0.96f, 1f), 20);
                    }
                }
                else if (ev.type == "black_flash")
                {
                    Vector3 bp = new Vector3(ev.x, ev.y, ev.z);
                    for (int bi = 0; bi < 3; bi++)
                    {
                        float ang = bi * 2.094f + UnityEngine.Random.Range(-0.4f, 0.4f);
                        Vector3 off = new Vector3(Mathf.Cos(ang) * 4.2f, UnityEngine.Random.Range(-1.2f, 2.8f), Mathf.Sin(ang) * 4.2f);
                        SpawnLightningBolt(bp - off * 0.5f, bp + off, bi == 1 ? 0x220408 : 0xff1024);
                    }
                    _vfx.EmitBurst(bp, 0xff1024, 56, 16f);
                    _vfx.EmitBurst(bp, 0x1a0308, 36, 14f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xff1024, 0.45f, 0x100206);
                    _ui.SpawnFloatText(bp + Vector3.up * 0.9f, "⚡ 黑闪!! +" + Mathf.RoundToInt(ev.value), new Color(1f, 0.20f, 0.26f), 32);
                    if (ev.text != null && ev.text.StartsWith("宿傩"))
                        _ui.SpawnFloatText(new Vector3(_engine.sukunaX, _engine.sukunaY + 2.4f, _engine.sukunaZ), "黑闪回血 +20%", new Color(0.45f, 1f, 0.65f), 22);
                    else
                        _ui.SpawnFloatText(new Vector3(_engine.gojoX, _engine.gojoY + 2.6f, _engine.gojoZ), "黑闪回血 +20%", new Color(0.45f, 1f, 0.65f), 22);
                }
                else if (ev.type == "gojo_bisected")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.35f, ev.z), 0x8a0d1c, 42, 10f);
                }
                else if (ev.type == "kashimo_intro_start")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef2ff, 48, 16f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe8f6ff, 30, 12f);
                }
                else if (ev.type == "kashimo_dive_bolt")
                {
                    Vector3 kp = new Vector3(ev.x, ev.y, ev.z);
                    SpawnLightningBolt(kp + new Vector3(UnityEngine.Random.Range(-4f, 4f), 8f, UnityEngine.Random.Range(-4f, 4f)),
                        kp + new Vector3(UnityEngine.Random.Range(-2.5f, 2.5f), -6f, UnityEngine.Random.Range(-2.5f, 2.5f)), 0x62f4ff);
                    _vfx.EmitBurst(kp, 0xe8f8ff, 14, 9f);
                }
                else if (ev.type == "kashimo_land")
                {
                    SpawnLightningBolt(new Vector3(ev.x, 38f, ev.z), new Vector3(ev.x, 0f, ev.z), 0x62f4ff);
                    SpawnLightningBolt(new Vector3(ev.x + 2.5f, 32f, ev.z - 2f), new Vector3(ev.x, 0f, ev.z), 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 9.5f, 0x45e8ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0x62f4ff, 64, 18f);
                }
                else if (ev.type == "kashimo_battle_start")
                {
                    _ui.ShowToast(ev.text, 2.4f);
                    SetCursorLocked(true);
                }
                else if (ev.type == "kashimo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.18f;
                        int fs = ev.value >= 200f ? 26 : 21;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "kashimo_bolt")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x58f2ff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0x58f2ff, 22, 10f);
                }
                else if (ev.type == "shrine_unlocked")
                {
                    Vector3 up = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 9.0f, 0xff2234, 0.65f, 0xffd848);
                    _vfx.EmitBurst(up, 0xff2234, 48, 16f);
                    _ui.ShowToast(ev.text, 3.2f);
                    _ui.SpawnFloatText(up + Vector3.up * 0.9f, "★ 伏魔御厨子 已解锁!", new Color(1f, 0.86f, 0.26f), 28);
                }
                else if (ev.type == "kashimo_retreat")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), 4.2f, 0x58f2ff, 0.35f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef6ff, 22, 11f);
                }
                else if (ev.type == "kashimo_spit_orb")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, ev.y, ev.z), 1.8f, 0x78f6ff, 0.28f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x8ef8ff, 18, 10f);
                }
                else if (ev.type == "lightning_orb_hit")
                {
                    Vector3 ip = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 3.4f, 0x4ae8ff, 0.36f, 0xffffff);
                    _vfx.EmitBurst(ip, 0x78f6ff, 34, 14f);
                    SpawnLightningBolt(ip + new Vector3(-1.4f, 1.2f, -0.8f), ip + new Vector3(1.2f, -0.6f, 0.9f), 0x7ef6ff);
                    SpawnLightningBolt(ip + new Vector3(1.0f, 1.4f, -1.2f), ip + new Vector3(-1.1f, -0.5f, 1.0f), 0xffffff);
                }
                else if (ev.type == "mba_activate")
                {
                    Vector3 mp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 8.0f, 0x58f2ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(mp, 0x58f2ff, 56, 16f);
                    _vfx.EmitBurst(mp, 0xa864ff, 36, 14f);
                    _ui.ShowToast("鹿紫云一发动「幻兽琥珀」！180 秒后自动崩解！", 2.8f);
                }
                else if (ev.type == "kashimo_staff_aoe")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), ev.radius > 0f ? ev.radius : 4.8f, 0x45e8ff, 0.42f, 0xffffff);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, 1.25f, ev.z), ev.value, 4.4f, 0x45e8ff, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.1f, ev.z), 0x7ef2ff, 24, 11f);
                }
                else if (ev.type == "paralyze_start")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe042, 32, 10f);
                    _ui.ShowToast(ev.text, 2.8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.9f, ev.z), "⚡ 麻痹 10s!", new Color(1f, 0.86f, 0.22f), 28);
                }
                else if (ev.type == "heian_transform")
                {
                    Vector3 hp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 11f, 0xff2234, 0.75f, 0xffe060);
                    _vfx.EmitBurst(hp, 0xff2234, 90, 22f);
                    _vfx.EmitBurst(hp, 0x1c0206, 50, 18f);
                    _ui.ShowToast("两面四手原身启动！血量与伤害翻倍，解锁 [Z] 世界斩！", 3.4f);
                }
                else if (ev.type == "world_slash_z_chant")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 4.2f, 0xff2234, 0.8f, 0xffffff);
                }
                else if (ev.type == "world_slash_z_fire")
                {
                    Vector3 fp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnSlashArc(fp, ev.value, 6.2f, 0xffffff, 0xff1e2e, 0.45f);
                    _vfx.EmitBurst(fp, 0xffffff, 64, 20f);
                    _vfx.EmitBurst(fp, 0xff2234, 48, 16f);
                }
                else if (ev.type == "waffle_grid_launch")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 48, 14f);
                }
                else if (ev.type == "waffle_grid_kill")
                {
                    Vector3 wp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.EmitBurst(wp, 0xffffff, 110, 26f);
                    _vfx.EmitBurst(wp, 0xff1e2d, 72, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 11f, 0xff2234, 0.7f, 0xffffff);
                }
                else if (ev.type == "world_slash_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 90, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2233, 60, 18f);
                }
                else if (ev.type == "world_slash_unlocked")
                {
                    SetCursorLocked(false);
                }
                else if (ev.type == "r3_intro_start")
                {
                    if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "r3_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 6.0f, 0xff2838, 0.55f, 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.value, 0.2f, ev.radius), 6.0f, 0xffd24c, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xff4048, 32, 12f);
                    _vfx.EmitBurst(new Vector3(ev.value, 0.8f, ev.radius), 0xffd848, 32, 12f);
                }
                else if (ev.type == "trial_open")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "trial_verdict")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 8.5f, ev.value > 0.5f ? 0xffe042 : 0x58c8ff, 0.65f, 0xffffff);
                    _ui.ShowToast(ev.text, 3.0f);
                }
                else if (ev.type == "trial_end")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(false);
                    SetCursorLocked(true);
                }
                else if (ev.type == "exec_sword_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffe048);
                }
                else if (ev.type == "exec_sword_slash")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0xffd848, 48, 16f);
                }
                else if (ev.type == "exec_sword_hit")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 9.0f, 0xffe042, 0.65f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.0f, ev.z), "处刑人之剑! -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.88f, 0.22f), 32);
                }
                else if (ev.type == "gavel_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), ev.radius > 0f ? ev.radius : 5.2f, 0xffc850, 0.45f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.7f, ev.z), 0xe6c070, 24, 11f);
                }
                else if (ev.type == "domain_amp_block")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "领域展延 -50%", new Color(1f, 0.88f, 0.44f), 20);
                }
                else if (ev.type == "yuji_beam_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff3248);
                }
                else if (ev.type == "yuji_piercing_blood")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff1020);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2838, 28, 12f);
                }
                else if (ev.type == "divergent_fist_prime")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 2.4f, 0x48c8ff, 0.42f, 0xffffff);
                }
                else if (ev.type == "divergent_fist_boom")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 3.6f, 0x38b8ff, 0.38f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x48c8ff, 26, 12f);
                }
                else if (ev.type == "pass_sword_dissolve")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe868, 72, 18f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 8.0f, 0xffd848, 0.65f, 0xffffff);
                }
                else if (ev.type == "yuji_dmg" || ev.type == "higu_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "output_drop")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), ev.text, new Color(1f, 0.62f, 0.28f), 19);
                }
                else if (ev.type == "r4_intro_start")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(false);
                    if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "maki_ambush_start" || ev.type == "kusa_intro_start")
                {
                    if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
                    if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
                    if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
                    SetCursorLocked(false);
                }
                else if (ev.type == "maki_ambush_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1e2d, 56, 16f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xff2234, 0.55f, 0xffffff);
                }
                else if (ev.type == "maki_parry_dismantle")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 22, 10f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.0f, 0x8cf4e0, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "看穿斩击！", new Color(0.60f, 1f, 0.88f), 24);
                }
                else if (ev.type == "maki_air_hop")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, ev.y, ev.z), 3.4f, 0xffffff, 0.42f, 0xb8fff0);
                }
                else if (ev.type == "maki_ssk_slash")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, 0xd8fff6, 0x208878);
                }
                else if (ev.type == "maki_iai_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                }
                else if (ev.type == "maki_iai_dash")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x8cf4e0);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff, 34, 14f);
                }
                else if (ev.type == "maki_dmg" || ev.type == "kusa_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), ev.value >= 200f ? 25 : 20);
                    }
                }
                else if (ev.type == "kusa_auto_intercept" || ev.type == "kusa_melee_intercept")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x72f4ff, 26, 12f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.4f, 0x6cf4ff, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), ev.text, new Color(0.55f, 0.96f, 1f), 22);
                }
                else if (ev.type == "kusa_domain_reduce")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "简易领域 -40%", new Color(0.55f, 0.96f, 1f), 20);
                }
                else if (ev.type == "kusa_domain_shatter")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), ev.radius > 0f ? ev.radius : 10.5f, 0x6cf4ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x6cf4ff, 68, 20f);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "kusa_energy_blade")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x6cf4ff, 44, 15f);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "kusa_evening_moon_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), ev.radius > 0f ? ev.radius : 10.5f, 0x72f4ff, 0.75f, 0xffffff);
                }
                else if (ev.type == "kusa_evening_moon_slash" || ev.type == "kusa_katana_slash")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.8f, 0x6cf4ff, 0xffffff);
                }
                else if (ev.type == "kusa_kick")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.6f, ev.z), 3.6f, 0xffffff, 0.42f, 0x6cf4ff);
                }
                else if (ev.type == "kusa_x_slash_kill")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1e2e, 90, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 64, 20f);
                }
                else if (ev.type == "miguel_prayer_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), ev.radius > 0f ? ev.radius : 11f, 0xffd248, 0.72f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.2f);
                }
                else if (ev.type == "miguel_dance_dodge")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 20, 8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "舞步回避！", new Color(1f, 0.86f, 0.34f), 22);
                }
                else if (ev.type == "miguel_domain_panic")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 8f, 0xff3642, 0.65f, 0xffe066);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd248, 52, 16f);
                    _ui.ShowToast(ev.text, 2.6f);
                }
                else if (ev.type == "miguel_punch")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.1f, ev.z), 3.6f, 0xffd248, 0.38f, 0xffffff);
                }
                else if (ev.type == "larue_heart_catch")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 7.2f, 0xff5ea8, 0.72f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff70b8, 42, 14f);
                    _ui.ShowToast("心抓硬直 0.6s！锁定强制牵引！", 2.2f);
                }
                else if (ev.type == "larue_hand_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), ev.radius > 0f ? ev.radius : 3.8f, 0xff5ea8, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xff82c0, 34, 13f);
                }
                else if (ev.type == "miguel_dmg" || ev.type == "larue_dmg" || ev.type == "choso_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        Color c = ev.type == "larue_dmg" ? new Color(1f, 0.64f, 0.86f)
                            : (ev.type == "choso_dmg" ? new Color(1f, 0.44f, 0.48f) : new Color(1f, 0.88f, 0.34f));
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, c, fs);
                    }
                }
                else if (ev.type == "r7_yuji_awaken_bf")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1626, 95, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x10080a, 54, 18f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 12f, 0xff1e2e, 0.80f, 0xffffff);
                }
                else if (ev.type == "r8_yuji_bf_stack")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), ev.text, new Color(1f, 0.28f, 0.34f), 26);
                }
                else if (ev.type == "yuji_scissor_cut")
                {
                    SpawnLightningBolt(new Vector3(ev.x, 0.6f, ev.z), new Vector3(ev.x2, 0.6f, ev.z2), 0xffffff);
                    SpawnLightningBolt(new Vector3(ev.x, 0.35f, ev.z), new Vector3(ev.x2, 0.35f, ev.z2), 0xff263c);
                    _vfx.EmitBurst(new Vector3(ev.x2, 0.8f, ev.z2), 0xffffff, 38, 14f);
                }
                else if (ev.type == "choso_supernova_boom")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius > 0f ? ev.radius : 5.5f, 0xd81024, 0.65f, 0xff9494);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe61428, 56, 18f);
                }
                else if (ev.type == "choso_piercing_blood")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff1e34);
                    SpawnLightningBolt(new Vector3(ev.x, ev.y + 0.1f, ev.z), new Vector3(ev.x2, ev.y2 + 0.1f, ev.z2), 0xff9494);
                }
                else if (ev.type == "choso_blood_shield" || ev.type == "choso_sacrifice_dome")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), ev.radius > 0f ? ev.radius : 3.2f, 0xd81024, 0.72f, 0xff6666);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "yuji_blood_shield_block")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "血盾 -35%", new Color(1f, 0.42f, 0.48f), 20);
                }
                else if (ev.type == "fuga_furnace_pillar")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 26f, 0xff8c1a, 1.1f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 3f, ev.z), 0xffaa22, 110, 26f);
                }
                else if (ev.type == "todo_swap_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 4.8f, 0xffe04c, 0.38f, 0x56f4ff);
                }
                else if (ev.type == "todo_swap_exec" || ev.type == "todo_swap_sukuna" || ev.type == "todo_projectile_dodge")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 5.6f, 0x48f2ff, 0.45f, 0xffe04c);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x48f2ff, 28, 12f);
                    _ui.ShowToast(ev.text, 1.8f);
                }
                else if (ev.type == "todo_feint_clap")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.3f, ev.z), 6.2f, 0xffdc48, 0.42f, 0xffffff);
                    _ui.ShowToast(ev.text, 1.8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "假动作!", new Color(1f, 0.88f, 0.32f), 26);
                }
                else if (ev.type == "sukuna_adapt_todo")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 9.0f, 0xffd248, 0.68f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.6f);
                }
                else if (ev.type == "todo_dropkick")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.0f, ev.z), 3.6f, 0x48f2ff, 0.38f, 0xffffff);
                }
                else if (ev.type == "todo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(0.55f, 0.96f, 1f), fs);
                    }
                }
                else if (ev.type == "yujo_aura_surge" || ev.type == "yujo_reveal")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius > 0f ? ev.radius : 12f, 0x52c8ff, 0.90f, 0xb858ff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.6f, ev.z), 0x6ce8ff, 58, 16f);
                }
                else if (ev.type == "yujo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 26 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(0.58f, 0.96f, 1f), fs);
                    }
                }
                else if (ev.type == "yujo_infinity_block")
                {
                    if (_infTxtCd <= 0f)
                    {
                        _infTxtCd = 0.45f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.4f, ev.z), "无下限免疫！", new Color(0.45f, 0.90f, 1f), 22);
                    }
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 2.8f, 0x4ad8ff, 0.36f, 0xffffff);
                }
                else if (ev.type == "yujo_clash_warn" || ev.type == "yujo_domain_clash_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 28f, 0x3b8eff, 0.90f, 0xff2842);
                    _vfx.EmitBurst(new Vector3(ev.x, 3.0f, ev.z), 0x6cc8ff, 56, 18f);
                }
                else if (ev.type == "yujo_domain_shatter")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 26f, 0xffffff, 0.85f, 0x48c8ff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.5f, ev.z), 0xa8e8ff, 88, 24f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "领域崩碎 · 术式熔断!", new Color(1f, 0.92f, 0.45f), 26);
                }
                else if (ev.type == "yujo_clumsy_open")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "躯壳不适应 · 破绽!", new Color(1f, 0.86f, 0.38f), 22);
                }
                else if (ev.type == "yujo_recorder_freeze")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.4f, ev.z), 12f, 0xb848ff, 0.75f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0xc864ff, 48, 14f);
                }
                else if (ev.type == "yujo_purple_detonate")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 30f, 0xb842ff, 1.1f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.4f, ev.z), 0xd870ff, 110, 28f);
                }
                else if (ev.type == "yujo_collapse")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.6f, ev.z), 0x8090a8, 42, 10f);
                }
                else if (ev.type == "angel_ladder_fire")
                {
                    _jacobStrikeFlashT = ev.value;
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius * 2.0f, 0xffdc64, 0.90f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.2f, ev.z), 0xffe47c, 64, 22f);
                }
                else if (ev.type == "angel_climb_strike")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 3.0f, ev.z), 14f, 0xff3246, 0.72f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 3.2f, ev.z), 0xffc852, 72, 24f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "逆光攀梯! -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.90f, 0.38f), 28);
                }
                else if (ev.type == "sukuna_four_arms_restore")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 20f, 0xff2842, 0.88f, 0xffdc64);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.0f, ev.z), 0xff5a5a, 80, 22f);
                }
                else if (ev.type == "megumi_puddle_warn")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.14f, ev.z), ev.radius * 2.0f, 0x3878ff, ev.value, 0x0a0a18);
                }
                else if (ev.type == "nobara_resonance_impact")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.4f, ev.z), 24f, 0xff203c, 0.95f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.6f, ev.z), 0xff3450, 96, 26f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.9f, ev.z), "共 鸣 !!", new Color(1f, 0.28f, 0.40f), 34);
                }
                else if (ev.type == "canon_ending_blobkuna")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 1.0f, ev.z), 0x4c1836, 70, 14f);
                }
                else if (ev.type == "if_ending_reign")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.0f, ev.z), 30f, 0xff1c32, 1.1f, 0xffd258);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.5f, ev.z), 0xff3a48, 98, 28f);
                }
                else if (ev.type == "r4_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), 7.5f, 0x72f0ff, 0.62f, 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.value, 0.22f, ev.radius), 8.5f, 0xb848ff, 0.68f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.9f, ev.z), 0x72f0ff, 44, 14f);
                    _vfx.EmitBurst(new Vector3(ev.value, 1.1f, ev.radius), 0xc864ff, 52, 16f);
                }
                else if (ev.type == "yuta_domain_open")
                {
                    _vfx.SpawnShockRing(new Vector3(0f, 0.3f, 0f), 28f, 0xff82b2, 0.95f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(0f, 4f, 0f), 0xffb2d2, 68, 22f);
                }
                else if (ev.type == "yuta_domain_clash")
                {
                    _vfx.SpawnShockRing(new Vector3(0f, 0.3f, 0f), 24f, 0xff2234, 0.8f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.8f);
                }
                else if (ev.type == "jacob_ladder_charge")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xffe466, 0.85f, 0xffffff);
                }
                else if (ev.type == "jacob_blocked")
                {
                    _jacobStrikeFlashT = 0.45f;
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 6.5f, 0xffe048, 0.55f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.2f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "弥虚葛笼 · 免疫必中!", new Color(1f, 0.90f, 0.34f), 24);
                }
                else if (ev.type == "jacob_ladder_hit")
                {
                    _jacobStrikeFlashT = 0.65f;
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xfff099, 80, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 10f, 0xffe042, 0.7f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.0f, ev.z), "雅各布天梯 -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.90f, 0.32f), 30);
                }
                else if (ev.type == "hwb_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 4.2f, 0xffdc48, 0.45f, 0xffffff);
                }
                else if (ev.type == "hwb_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 12, 6f);
                }
                else if (ev.type == "hwb_shatter")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 48, 16f);
                    _ui.ShowToast(ev.text, 2.2f);
                }
                else if (ev.type == "yuta_katana_slash" || ev.type == "yuta_mimic_dismantle")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, ev.type == "yuta_mimic_dismantle" ? 0xff4254 : 0x8ef4ff, 0xffffff);
                }
                else if (ev.type == "yuta_thin_ice")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.1f, ev.z), 4.6f, 0xb8f6ff, 0.42f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe6fcff, 34, 14f);
                }
                else if (ev.type == "yuta_cursed_speech_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), ev.radius > 0f ? ev.radius : 5.5f, 0xc864ff, 0.55f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.6f, ev.z), "「别动！」", new Color(0.86f, 0.52f, 1f), 26);
                }
                else if (ev.type == "yuta_cursed_speech_hit")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.30f, ev.z), 5.5f, 0x9c28ff, 0.45f, 0xffffff);
                }
                else if (ev.type == "yuta_shikigami_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 4.4f, 0x72d8ff, 0.70f, 0xffffff);
                }
                else if (ev.type == "yuta_shikigami_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x88e8ff, 34, 14f);
                }
                else if (ev.type == "yuta_beam_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff82dc);
                }
                else if (ev.type == "yuta_love_beam")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x8cf6ff);
                    SpawnLightningBolt(new Vector3(ev.x, ev.y + 0.15f, ev.z), new Vector3(ev.x2, ev.y2 + 0.15f, ev.z2), 0xff66cc);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff94e0, 42, 16f);
                }
                else if (ev.type == "rika_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 5.5f, 0xb848ff, 0.48f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xc864ff, 32, 13f);
                }
                else if (ev.type == "rika_grab_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 3.8f, 0xff2848, 0.65f, 0xffffff);
                }
                else if (ev.type == "rika_grab_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xa832ff, 30, 12f);
                }
                else if (ev.type == "yuji_blood_burst_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.26f, ev.z), 3.8f, 0xff2234, 0.60f, 0xffffff);
                }
                else if (ev.type == "yuji_blood_burst_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xd81024, 42, 14f);
                }
                else if (ev.type == "yuta_finisher_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), 10f, 0xff2234, 0.85f, 0xffffff);
                }
                else if (ev.type == "yuta_finisher_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 110, 26f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2234, 72, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.30f, ev.z), 18f, 0xff82b2, 0.85f, 0xffffff);
                }
                else if (ev.type == "yuta_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "defeat")
                {
                    SetCursorLocked(false);
                    _audio.PlayDeathMusic(true);
                }
                else if (ev.type == "marvel_phone_to_shinjuku" || ev.type == "marvel_battle_start")
                {
                    if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
                    _camYaw = 0f; _camPitch = -0.10f;
                    if (ev.type == "marvel_battle_start") SetCursorLocked(true);
                }
                else if (ev.type == "marvel_sausage_swing")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.8f, 0xff2838, 0xffb8a0);
                }
                else if (ev.type == "marvel_sausage_10_web" || ev.type == "marvel_antman_start" || ev.type == "marvel_mj_summon"
                    || ev.type == "marvel_domain_clash" || ev.type == "marvel_ult_end" || ev.type == "marvel_boss_bf_blocked")
                {
                    _ui.ShowToast(ev.text, 2.8f);
                    if (ev.type == "marvel_domain_clash")
                        _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 18f, 0xffdc48, 0.75f, 0xffffff);
                }
                else if (ev.type == "marvel_zakou_cast")
                {
                    _ui.ShowToast(ev.text, 1.8f);
                }
                else if (ev.type == "marvel_zakou_hit")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "砸口！-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.92f, 0.36f), 25);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 18, 9f);
                }
                else if (ev.type == "marvel_antman_appear")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 5.6f, 0xff2e3a, 0.55f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.1f, ev.z), "蚁人现身！-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.36f, 0.38f), 26);
                }
                else if (ev.type == "marvel_ult_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 22f, 0xffd22e, 0.85f, 0xff2a3c);
                    _ui.ShowToast("流逝凄惨庭 · 67 餐厅降临！", 2.8f);
                }
                else if (ev.type == "marvel_summon_web")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                }
                else if (ev.type == "marvel_web_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xf6f8ff, 14, 7f);
                }
                else if (ev.type == "marvel_boss_dmg")
                {
                    Color col = ev.text == "中毒" ? new Color(0.84f, 0.72f, 0.16f) : new Color(1f, 0.88f, 0.34f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, col, ev.value >= 1200f ? 24 : 20);
                }
                else if (ev.type == "spidey_dmg")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.28f, 0.34f), 22);
                }
                else if (ev.type == "marvel_finisher_shout")
                {
                    _ui.ShowToast("宿傩的爸爸是宿建国！", 2.4f);
                }
                else if (ev.type == "marvel_sukuna_sludge")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0x381224, 60, 14f);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.0f, ev.z), 0x52c8ff, 28, 10f);
                }
                else if (ev.type == "victory")
                {
                    SetCursorLocked(false);
                }
            }
        }


        private void SpawnLightningBolt(Vector3 a, Vector3 b, int hex)
        {
            FxBolt bolt = null;
            while (_boltPool.Count > 0)
            {
                FxBolt candidate = _boltPool.Pop();
                if (candidate != null && candidate.go != null && candidate.lr != null) { bolt = candidate; break; }
            }
            if (bolt == null)
            {
                GameObject go = new GameObject("AgitoBolt");
                go.transform.SetParent(_root.transform, false);
                LineRenderer newLr = go.AddComponent<LineRenderer>();
                newLr.positionCount = 7;
                newLr.startWidth = 0.24f; newLr.endWidth = 0.14f;
                bolt = new FxBolt { go = go, lr = newLr };
            }
            else
            {
                bolt.go.SetActive(true);
            }
            LineRenderer lr = bolt.lr;
            int segs = 7;
            lr.positionCount = segs;
            lr.startWidth = 0.24f; lr.endWidth = 0.14f;
            lr.sharedMaterial = ProceduralMaterials.Unlit(hex, 3.2f);
            for (int i = 0; i < segs; i++)
            {
                float u = i / (float)(segs - 1);
                Vector3 p = Vector3.Lerp(a, b, u);
                if (i > 0 && i < segs - 1)
                    p += new Vector3(UnityEngine.Random.Range(-0.9f, 0.9f), UnityEngine.Random.Range(-0.5f, 0.8f), UnityEngine.Random.Range(-0.9f, 0.9f));
                lr.SetPosition(i, p);
            }
            bolt.t = 0f;
            bolt.dur = 0.22f;
            _tempBolts.Add(bolt);
        }

        private void TickTempBolts(float dt)
        {
            for (int i = _tempBolts.Count - 1; i >= 0; i--)
            {
                FxBolt b = _tempBolts[i];
                b.t += dt;
                if (b.t >= b.dur)
                {
                    if (b.go != null)
                    {
                        if (_boltPool.Count < MAX_BOLT_POOL) { b.go.SetActive(false); _boltPool.Push(b); }
                        else Destroy(b.go);
                    }
                    _tempBolts.RemoveAt(i);
                }
            }
        }

        private void RecycleOrbsByKind(HashSet<int> alive)
        {
            _deadIdsScratch.Clear();
            foreach (var kv in _orbViews)
            {
                if (!alive.Contains(kv.Key)) _deadIdsScratch.Add(kv.Key);
            }
            for (int i = 0; i < _deadIdsScratch.Count; i++)
            {
                int id = _deadIdsScratch[i];
                GameObject go = _orbViews[id];
                if (go != null)
                {
                    if (_orbViewKinds.TryGetValue(id, out string kind))
                    {
                        if (!_orbPools.TryGetValue(kind, out Stack<GameObject> pool))
                        {
                            pool = new Stack<GameObject>();
                            _orbPools[kind] = pool;
                        }
                        if (pool.Count < MAX_ORB_POOL_PER_KIND) { go.SetActive(false); pool.Push(go); }
                        else Destroy(go);
                    }
                    else Destroy(go);
                }
                _orbViews.Remove(id);
                _orbViewKinds.Remove(id);
            }
        }

        private void RecycleViews(Dictionary<int, GameObject> dict, HashSet<int> alive, Stack<GameObject> pool, int maxPool)
        {
            _deadIdsScratch.Clear();
            foreach (var kv in dict)
            {
                if (!alive.Contains(kv.Key)) _deadIdsScratch.Add(kv.Key);
            }
            for (int i = 0; i < _deadIdsScratch.Count; i++)
            {
                int id = _deadIdsScratch[i];
                GameObject go = dict[id];
                if (go != null)
                {
                    if (pool.Count < maxPool) { go.SetActive(false); pool.Push(go); }
                    else Destroy(go);
                }
                dict.Remove(id);
            }
        }
    }
}
