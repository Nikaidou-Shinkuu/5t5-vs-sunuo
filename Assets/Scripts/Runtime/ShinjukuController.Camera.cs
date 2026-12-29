// Partial module of ShinjukuController: camera orchestration across intros, battles, cutscenes & endings.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WarGod.Core;

namespace WarGod.Runtime
{
    public partial class ShinjukuController : MonoBehaviour
    {
        private void UpdateCamera(float dt)
        {
            if (_cam == null || _engine == null) return;
            ShinjukuEngine e = _engine;
            Vector3 shakeOff = e.shake > 0f
                ? new Vector3(UnityEngine.Random.Range(-e.shake, e.shake), UnityEngine.Random.Range(-e.shake, e.shake), 0f) * 0.25f
                : Vector3.zero;

            if (e.phase == ShinjukuPhase.IntroOrbit)
            {
                _cam.fieldOfView = 52f;
                float r = 13.5f;
                Vector3 pos = new Vector3(Mathf.Sin(e.orbitAngle) * r, 4.6f, Mathf.Cos(e.orbitAngle) * r);
                _cam.transform.position = pos;
                _cam.transform.LookAt(new Vector3(0f, 1.5f, 0f));
                return;
            }
            if (e.phase == ShinjukuPhase.OpeningCharge || e.phase == ShinjukuPhase.OpeningDodge || e.phase == ShinjukuPhase.RuinTransition)
            {
                _cam.fieldOfView = 56f;
                _cam.transform.position = new Vector3(e.sukunaX * 0.5f, 3.6f, 8.8f) + shakeOff;
                _cam.transform.LookAt(new Vector3(0f, 2.0f, -34f));
                return;
            }
            if (e.phase == ShinjukuPhase.GojoLanding)
            {
                _cam.fieldOfView = 50f;
                Vector3 pos = new Vector3(e.sukunaX + 3.2f, 2.8f, e.sukunaZ + 6.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, pos, Mathf.Clamp01(dt * 6f));
                Vector3 look = Vector3.Lerp(new Vector3(0f, 1.5f, e.sukunaZ), new Vector3(e.gojoX, e.gojoY + 1.3f, e.gojoZ), 0.72f);
                _cam.transform.LookAt(look);
                return;
            }
            if (e.phase == ShinjukuPhase.WorldSlash)
            {
                _cam.fieldOfView = 48f;
                Vector3 side = new Vector3(e.sukunaX + 12f, 4.2f, (e.sukunaZ + e.gojoZ) * 0.5f + 8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, side, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.gojoX, 1.4f, e.gojoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.KashimoIntro)
            {
                if (!e.kashimoLanded)
                {
                    // High aerial bird's-eye camera looking steeply downward past diving Kashimo
                    // onto the ruined Shinjuku city, Sukuna, and Gojo's bisected corpse below!
                    _cam.fieldOfView = 58f;
                    Vector3 aerialPos = new Vector3(e.kashimoX + 6.2f, e.kashimoY + 9.2f, e.kashimoZ - 5.0f) + shakeOff;
                    Vector3 aerialLook = new Vector3(e.kashimoX * 0.55f, Mathf.Max(0f, e.kashimoY - 9.5f), e.kashimoZ * 0.55f + 5.0f);
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, aerialPos, Mathf.Clamp01(dt * 8f));
                    _cam.transform.LookAt(aerialLook);
                }
                else
                {
                    // Ground confrontation sweep framing Kashimo & Sukuna
                    _cam.fieldOfView = 52f;
                    Vector3 gPos = new Vector3(e.kashimoX + 7.5f, 3.4f, e.kashimoZ + 8.5f) + shakeOff;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, gPos, Mathf.Clamp01(dt * 5f));
                    _cam.transform.LookAt(new Vector3(e.kashimoX, 1.5f, e.kashimoZ));
                }
                return;
            }

            if (e.phase == ShinjukuPhase.HeianTransform)
            {
                _cam.fieldOfView = 46f;
                float a = e.phaseT * 0.9f;
                Vector3 hPos = new Vector3(e.sukunaX + Mathf.Sin(a) * 5.8f, 2.4f, e.sukunaZ + Mathf.Cos(a) * 5.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, hPos, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.6f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KashimoWaffleFinisher)
            {
                _cam.fieldOfView = 56f;
                Vector3 mid = new Vector3((e.sukunaX + e.kashimoX) * 0.5f, 3.2f, (e.sukunaZ + e.kashimoZ) * 0.5f);
                Vector3 wPos = mid + new Vector3(14f, 6.2f, 12f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, wPos, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kashimoX, 1.8f, e.kashimoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YujiHigurumaIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 ip = new Vector3(e.sukunaX + 10.5f, 6.2f, e.sukunaZ + 6.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(0f, Mathf.Max(1.6f, e.yujiY * 0.45f), -6f));
                return;
            }
            if (e.phase == ShinjukuPhase.DeadlySentencing)
            {
                _cam.fieldOfView = 56f;
                Vector3 cp = new Vector3(0f, 4.4f, 5.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, cp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(0f, 3.8f, -13.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.HigurumaPassSword)
            {
                _cam.fieldOfView = 46f;
                Vector3 pp = new Vector3(e.sukunaX + 2.8f, 2.2f, e.sukunaZ + 4.4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, pp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.35f, e.sukunaZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YutaYujiIntro)
            {
                _cam.fieldOfView = 54f;
                Vector3 ip = new Vector3(e.sukunaX + 11.2f, 6.8f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(2.2f, Mathf.Max(1.8f, e.yutaY * 0.42f), -7f));
                return;
            }
            if (e.phase == ShinjukuPhase.YutaWorldSlashFinisher)
            {
                _cam.fieldOfView = 52f;
                Vector3 mid = new Vector3((e.sukunaX + e.yutaX) * 0.5f, 2.6f, (e.sukunaZ + e.yutaZ) * 0.5f);
                Vector3 wp = mid + new Vector3(13f, 5.2f, 10f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, wp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.yutaX, 1.8f, e.yutaZ));
                return;
            }

            if (e.phase == ShinjukuPhase.MakiAmbush)
            {
                _cam.fieldOfView = 54f;
                Vector3 mp = new Vector3(e.sukunaX + 7.5f, 3.4f, e.sukunaZ + 12.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, mp, Mathf.Clamp01(dt * 7f));
                _cam.transform.LookAt(new Vector3(0f, 1.4f, (e.sukunaZ + e.makiZ) * 0.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.MakiBlackFlashFinisher)
            {
                _cam.fieldOfView = 50f;
                Vector3 bp = new Vector3((e.sukunaX + e.makiX) * 0.5f + 9.5f, 3.6f, (e.sukunaZ + e.makiZ) * 0.5f + 7.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, bp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.makiX, 1.5f, e.makiZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KusakabeIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 kp = new Vector3(e.kusaX + 10.2f, 5.2f, e.kusaZ + 10.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, kp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kusaX, 1.2f, e.kusaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KusakabeXSlashFinisher)
            {
                _cam.fieldOfView = 50f;
                Vector3 xp = new Vector3(e.kusaX + 8.5f, 3.8f, e.kusaZ + 11.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, xp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kusaX, 1.5f, e.kusaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.MiguelLarueIntro)
            {
                _cam.fieldOfView = 54f;
                Vector3 mp = new Vector3(9.5f, 4.6f, 8.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, mp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(0.5f, 1.4f, -10.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.YujiReturnBlackFlash)
            {
                _cam.fieldOfView = 50f;
                Vector3 yp = new Vector3(e.sukunaX + 7.5f, 3.2f, e.sukunaZ + 6.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, yp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.4f, e.sukunaZ - 0.8f));
                return;
            }
            if (e.phase == ShinjukuPhase.FugaFurnaceClimax)
            {
                _cam.fieldOfView = 62f;
                float a = e.fugaClimaxT * 0.25f;
                Vector3 fp = new Vector3(Mathf.Sin(a) * 26f, 10.5f, Mathf.Cos(a) * 24f - 4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, fp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(0f, e.fugaClimaxStage >= 1 ? 6.5f : 2.5f, -6f));
                return;
            }
            if (e.phase == ShinjukuPhase.TodoYujiIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 tp = new Vector3(e.todoX + 6.2f, 2.8f, e.todoZ + 8.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, tp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3((e.todoX + e.yujiX) * 0.5f, 1.5f, e.todoZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujoTeaserOutro)
            {
                _cam.fieldOfView = 46f;
                float zOff = Mathf.Lerp(13.5f, 5.2f, Mathf.Clamp01(e.yujoOutroT / 5.5f));
                Vector3 yp = new Vector3(0.8f, 2.2f, e.yujoZ + zOff) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, yp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 1.65f, e.yujoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YujoPurpleClimax)
            {
                _cam.fieldOfView = 50f;
                Vector3 side = new Vector3(e.yujoX + 8.5f, 3.2f, (e.yujoZ + e.sukunaZ) * 0.5f + 4.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, side, Mathf.Clamp01(dt * 4.5f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 1.8f, e.yujoZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujoCollapseOutro)
            {
                _cam.fieldOfView = 48f;
                Vector3 cp = new Vector3(e.yujoX + 4.8f, 2.6f, e.yujoZ + 5.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, cp, Mathf.Clamp01(dt * 3.5f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 0.5f, e.yujoZ + 0.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.AngelIntro)
            {
                _cam.fieldOfView = 56f;
                Vector3 ap = new Vector3(6.8f, 5.2f, 9.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ap, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.angelX, e.angelY - 0.6f, e.angelZ));
                return;
            }
            if (e.phase == ShinjukuPhase.AngelClimbFinisher)
            {
                _cam.fieldOfView = 54f;
                Vector3 fp = new Vector3(e.sukunaX + 7.5f, 3.8f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, fp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.angelX, Mathf.Max(1.4f, e.angelY * 0.5f), e.angelZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujiDomainIntro)
            {
                _cam.fieldOfView = 52f;
                float a = e.phaseT * 0.28f;
                Vector3 dp = new Vector3(Mathf.Sin(a) * 14.5f, 4.2f, Mathf.Cos(a) * 14.5f);
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, dp, Mathf.Clamp01(dt * 3.2f));
                _cam.transform.LookAt(new Vector3(0f, 1.5f, -3.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.NobaraResonanceCutscene)
            {
                if (e.r12ResonanceStage == 1)
                {
                    // Instant cinematic 3D cut to the isolated Jujutsu High dark ritual chamber!
                    _cam.fieldOfView = 40f;
                    _cam.transform.position = new Vector3(140.25f, 1.56f, 3.25f) + shakeOff * 0.25f;
                    _cam.transform.LookAt(new Vector3(140f, 1.32f, 0.35f));
                }
                else
                {
                    _cam.fieldOfView = 48f;
                    Vector3 np = new Vector3(e.sukunaX + 4.8f, 2.3f, e.sukunaZ + 5.8f) + shakeOff;
                    _cam.transform.position = np;
                    _cam.transform.LookAt(new Vector3(e.sukunaX, 1.5f, e.sukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.CanonEndingOutro)
            {
                _cam.fieldOfView = 46f;
                Vector3 ep = new Vector3(e.sukunaX + 3.8f, 2.0f, e.sukunaZ + 4.4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ep, Mathf.Clamp01(dt * 3.5f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 0.6f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.IfEndingOutro)
            {
                _cam.fieldOfView = 56f;
                Vector3 ip = new Vector3(e.sukunaX + 6.2f, 2.1f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 4.0f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.8f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelPhoneCutscene)
            {
                if (e.marvelCutsceneStage == 0)
                {
                    _cam.fieldOfView = 44f;
                    _cam.transform.position = new Vector3(241.35f, 1.65f, 3.35f);
                    _cam.transform.LookAt(new Vector3(240f, 1.28f, 0.25f));
                }
                else if (e.marvelCutsceneStage == 1)
                {
                    // Looking toward -Z: screen-left is +X, screen-right is -X. Aim at 239.20 so Fat Spidey (240.0) stands cleanly on the left half!
                    _cam.fieldOfView = 42f;
                    _cam.transform.position = new Vector3(239.35f, 1.48f, 3.65f);
                    _cam.transform.LookAt(new Vector3(239.20f, 1.12f, 0.0f));
                }
                else
                {
                    _cam.fieldOfView = 56f;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, new Vector3(e.spideyX + 4.8f, 3.2f, e.spideyZ + 8.5f), Mathf.Clamp01(dt * 4f));
                    _cam.transform.LookAt(new Vector3(e.bossSukunaX, 1.6f, e.bossSukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelFinisherOutro)
            {
                if (e.marvelFinisherStage == 0)
                {
                    _cam.fieldOfView = 48f;
                    _cam.transform.position = new Vector3(e.spideyX + 2.2f, 1.75f, e.spideyZ - 3.8f) + shakeOff * 0.4f;
                    _cam.transform.LookAt(new Vector3(e.spideyX, 1.25f, e.spideyZ));
                }
                else
                {
                    _cam.fieldOfView = 46f;
                    _cam.transform.position = new Vector3(e.bossSukunaX + 2.5f, 1.55f, e.bossSukunaZ + 3.2f) + shakeOff * 0.35f;
                    _cam.transform.LookAt(new Vector3(e.bossSukunaX, 0.55f, e.bossSukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelBattle)
            {
                float mDist = GameMath.Hypot(e.bossSukunaX - e.spideyX, e.bossSukunaZ - e.spideyZ);
                if (e.lockOn && mDist > 0.65f)
                {
                    float tYaw = Mathf.Atan2(-(e.bossSukunaX - e.spideyX), -(e.bossSukunaZ - e.spideyZ));
                    _camYaw += GameMath.AngleDiff(_camYaw, tYaw) * Mathf.Clamp01(dt * 8.5f);
                }
                if (_isFps)
                {
                    _cam.fieldOfView = 72f;
                    float cp = Mathf.Cos(_camPitch);
                    Vector3 fwd = new Vector3(-Mathf.Sin(_camYaw) * cp, Mathf.Sin(_camPitch), -Mathf.Cos(_camYaw) * cp);
                    _cam.transform.position = new Vector3(e.spideyX, 1.68f, e.spideyZ) + shakeOff;
                    _cam.transform.LookAt(_cam.transform.position + fwd * 12f);
                }
                else
                {
                    _cam.fieldOfView = e.marvelDomainActive ? 58f : 52f;
                    float dist = e.marvelDomainActive ? 12.2f : 10.6f;
                    Vector3 back = new Vector3(Mathf.Sin(_camYaw) * dist, (e.marvelDomainActive ? 5.6f : 4.8f) - _camPitch * 4.5f, Mathf.Cos(_camYaw) * dist);
                    Vector3 want = new Vector3(e.spideyX, 0f, e.spideyZ) + back;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, want, Mathf.Clamp01(dt * 12f)) + shakeOff;
                    Vector3 lookAt = e.lockOn
                        ? Vector3.Lerp(new Vector3(e.spideyX, 1.45f, e.spideyZ), new Vector3(e.bossSukunaX, 1.55f, e.bossSukunaZ), 0.48f)
                        : new Vector3(e.spideyX, 1.6f, e.spideyZ);
                    _cam.transform.LookAt(lookAt);
                }
                return;
            }

            // Lock-on smooth yaw tracking during active duels (paused briefly during Maki zero-CE stealth!)
            float ex = e.ActiveEnemyX(), ez = e.ActiveEnemyZ();
            float gDist = GameMath.Hypot(ex - e.sukunaX, ez - e.sukunaZ);
            bool inDuel = e.phase == ShinjukuPhase.Battle || e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || (e.phase == ShinjukuPhase.MakiBattle && e.makiStealthT <= 0f) || e.phase == ShinjukuPhase.KusakabeBattle || e.phase == ShinjukuPhase.MiguelLarueBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.YujoBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand;
            if (e.lockOn && inDuel && gDist > 0.65f)
            {
                float targetYaw = Mathf.Atan2(-(ex - e.sukunaX), -(ez - e.sukunaZ));
                float pullSpeed = (e.phase == ShinjukuPhase.MiguelLarueBattle && e.larueHeartPullT > 0f) ? 14.0f : 8.5f;
                _camYaw += GameMath.AngleDiff(_camYaw, targetYaw) * Mathf.Clamp01(dt * pullSpeed);
            }

            if (_isFps)
            {
                _cam.fieldOfView = 72f;
                float cp = Mathf.Cos(_camPitch);
                Vector3 fwd = new Vector3(-Mathf.Sin(_camYaw) * cp, Mathf.Sin(_camPitch), -Mathf.Cos(_camYaw) * cp);
                _cam.transform.position = new Vector3(e.sukunaX, 1.62f, e.sukunaZ) + shakeOff;
                _cam.transform.LookAt(_cam.transform.position + fwd * 12f);
            }
            else
            {
                _cam.fieldOfView = 52f;
                float dist = 10.5f;
                Vector3 back = new Vector3(Mathf.Sin(_camYaw) * dist, 4.8f - _camPitch * 4.5f, Mathf.Cos(_camYaw) * dist);
                Vector3 want = new Vector3(e.sukunaX, 0f, e.sukunaZ) + back;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, want, Mathf.Clamp01(dt * 12f)) + shakeOff;
                Vector3 lookAt = e.lockOn
                    ? Vector3.Lerp(new Vector3(e.sukunaX, 1.4f, e.sukunaZ), new Vector3(ex, 1.4f, ez), 0.42f)
                    : new Vector3(e.sukunaX, 1.6f, e.sukunaZ);
                _cam.transform.LookAt(lookAt);
            }
        }

    }
}
