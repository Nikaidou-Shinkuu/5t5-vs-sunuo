// Partial module of ShinjukuController: 3D rig & VFX visual synchronization (Rounds 1-12 + Marvel).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WarGod.Core;

namespace WarGod.Runtime
{
    public partial class ShinjukuController : MonoBehaviour
    {
        private static void PoseArticulatedLimbs(
            ShinjukuCharRig rig,
            float legSwing,
            float realT,
            bool attacking = false,
            float atkPhase = 0.5f,
            bool handsign = false,
            bool lowerHandsign = false,
            float guardBendL = -24f,
            float guardBendR = -28f)
        {
            if (rig == null) return;
            float absSwing = Mathf.Abs(legSwing);
            if (rig.shinL != null)
            {
                float bendL = absSwing > 1f
                    ? (10f + Mathf.Max(0f, legSwing) * 1.05f + absSwing * 0.28f)
                    : 7f;
                rig.shinL.localEulerAngles = new Vector3(Mathf.Clamp(bendL, 5f, 54f), 0f, 0f);
            }
            if (rig.shinR != null)
            {
                float bendR = absSwing > 1f
                    ? (10f + Mathf.Max(0f, -legSwing) * 1.05f + absSwing * 0.28f)
                    : 7f;
                rig.shinR.localEulerAngles = new Vector3(Mathf.Clamp(bendR, 5f, 54f), 0f, 0f);
            }

            float breath = Mathf.Sin(realT * 2.8f) * 3.2f;
            if (rig.forearmL != null)
            {
                if (handsign && !lowerHandsign)
                    rig.forearmL.localEulerAngles = new Vector3(-56f, 28f, -14f);
                else if (attacking)
                    rig.forearmL.localEulerAngles = new Vector3(-40f, 12f, 0f);
                else
                    rig.forearmL.localEulerAngles = new Vector3(guardBendL - absSwing * 0.42f + breath, 8f, 0f);
            }
            if (rig.forearmR != null)
            {
                if (handsign && !lowerHandsign)
                    rig.forearmR.localEulerAngles = new Vector3(-56f, -28f, 14f);
                else if (attacking)
                {
                    float snap = Mathf.Lerp(-60f, -12f, Mathf.Sin(Mathf.Clamp01(atkPhase) * Mathf.PI));
                    rig.forearmR.localEulerAngles = new Vector3(snap, -10f, 0f);
                }
                else
                    rig.forearmR.localEulerAngles = new Vector3(guardBendR - absSwing * 0.42f - breath, -8f, 0f);
            }
            if (rig.forearmL2 != null)
            {
                rig.forearmL2.localEulerAngles = lowerHandsign
                    ? new Vector3(-58f, 30f, -16f)
                    : new Vector3(-28f - absSwing * 0.30f, 10f, 0f);
            }
            if (rig.forearmR2 != null)
            {
                rig.forearmR2.localEulerAngles = lowerHandsign
                    ? new Vector3(-58f, -30f, 16f)
                    : new Vector3(-28f - absSwing * 0.30f, -10f, 0f);
            }
        }

        private void SyncVisuals(float dt)
        {
            ShinjukuEngine e = _engine;
            EnsureAssetsForPhase(e.phase);
            if (e.IsMarvelPhase())
            {
                SyncMarvelVisuals(dt);
                return;
            }
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int rc = 0; rc < _raccoonPool.Length; rc++) if (_raccoonPool[rc] != null) _raccoonPool[rc].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            bool yutaDomVis = e.yutaDomainOpen && e.yutaDomainSuppressT <= 0f;
            bool yujiDomVis = e.IsRound12Phase() && e.phase != ShinjukuPhase.IfEndingOutro;
            ApplyShinjukuLighting(e.inRuins, e.shrineActive, e.uvActive, yutaDomVis, yujiDomVis);

            // Rooftop opposite skyscraper purple glow flaring wildly during OpeningCharge!
            if (_rooftopView != null && _rooftopView.root.activeSelf)
            {
                float pulse = 1f + Mathf.Sin(e.realT * 3.8f) * 0.14f;
                float flare = e.phase == ShinjukuPhase.OpeningCharge ? (1f + e.openingFlare * 5.2f) : pulse;
                _rooftopView.purpleBeaconOrb.transform.localScale = Vector3.one * (3.2f * flare);
                _rooftopView.purpleBeaconHalo.transform.localScale = Vector3.one * (10.5f * flare);
                _rooftopView.purpleBeaconHalo.transform.LookAt(_cam.transform.position);
                _rooftopView.purpleBeaconLight.intensity = 4.2f + (e.phase == ShinjukuPhase.OpeningCharge ? e.openingFlare * 28f : 0f);
                _rooftopView.purpleBeaconMat.color = Color.Lerp(new Color(0.66f, 0.24f, 0.96f), new Color(1f, 0.85f, 1f), e.openingFlare);
                _rooftopView.DrawTrafficInstanced();
            }

            // Giant opening 200% Purple Sphere rushing across the skyline!
            if (_openingPurpleOrb != null)
            {
                _openingPurpleOrb.SetActive(e.openingPurpleActive);
                if (e.openingPurpleActive)
                {
                    _openingPurpleOrb.transform.localPosition = new Vector3(0f, 2.2f, e.openingPurpleZ);
                    _openingPurpleOrb.transform.localScale = Vector3.one * (9.2f + Mathf.Sin(e.realT * 28f) * 0.7f);
                }
            }

            // Unlimited Void Black Sphere + Black Hole overhead
            if (_uvSphereGo != null && _uvBlackHoleGo != null)
            {
                _uvSphereGo.SetActive(e.uvActive);
                _uvBlackHoleGo.SetActive(e.uvActive);
                if (e.uvActive)
                {
                    _uvSphereGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    _uvBlackHoleGo.transform.position = new Vector3(e.gojoX * 0.5f, 24f, e.gojoZ * 0.5f - 10f);
                    _uvBlackHoleGo.transform.LookAt(_cam.transform.position);
                }
            }

            // World-Cutting Slash rift blade (Gojo climax + Ch. 251 Yuta finisher!)
            if (_worldSlashBladeGo != null)
            {
                bool showGojoRift = e.phase == ShinjukuPhase.WorldSlash && e.worldSlashT >= 0.65f && e.worldSlashT <= 1.8f;
                bool showYutaRift = e.phase == ShinjukuPhase.YutaWorldSlashFinisher && e.yutaSlashFinisherT >= 1.05f && e.yutaSlashFinisherT <= 2.05f;
                _worldSlashBladeGo.SetActive(showGojoRift || showYutaRift);
                if (showGojoRift)
                {
                    _worldSlashBladeGo.transform.position = new Vector3(e.gojoX, 1.45f, e.gojoZ);
                    _worldSlashBladeGo.transform.eulerAngles = new Vector3(0f, e.sukunaYaw * Mathf.Rad2Deg, -14f);
                }
                else if (showYutaRift)
                {
                    _worldSlashBladeGo.transform.position = new Vector3(e.yutaX, 1.55f, e.yutaZ);
                    _worldSlashBladeGo.transform.eulerAngles = new Vector3(0f, e.sukunaYaw * Mathf.Rad2Deg, 16f);
                }
            }

            // Sukuna rig (swap seamlessly between Meguna and 4-Armed True-Form Heian Sukuna!)
            bool isFight = e.phase == ShinjukuPhase.Battle || e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || e.phase == ShinjukuPhase.MakiBattle || e.phase == ShinjukuPhase.KusakabeBattle || e.phase == ShinjukuPhase.MiguelLarueBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.YujoBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand;
            bool showHeian = e.heianForm;
            bool hideBody = (_isFps && isFight) || e.phase == ShinjukuPhase.CanonEndingOutro;
            ShinjukuCharRig activeSukuna = showHeian ? _heianRig : _sukunaRig;
            if (_sukunaRig != null) _sukunaRig.root.SetActive(!hideBody && !showHeian);
            if (_heianRig != null) _heianRig.root.SetActive(!hideBody && showHeian);
            if (activeSukuna != null)
            {
                if (!showHeian)
                {
                    if (_sukunaRig.leftHandGroup != null) _sukunaRig.leftHandGroup.gameObject.SetActive(!e.woundedMeguna);
                    if (_sukunaRig.kamutokeProp != null) _sukunaRig.kamutokeProp.gameObject.SetActive(e.woundedMeguna);
                }
                activeSukuna.root.transform.position = new Vector3(e.sukunaX, e.sukunaY, e.sukunaZ);
                activeSukuna.root.transform.rotation = Quaternion.Euler(0f, e.sukunaYaw * Mathf.Rad2Deg, 0f);
                float mv = GameMath.Hypot(e.sukunaVx, e.sukunaVz);
                float swing = mv > 0.6f ? Mathf.Sin(e.realT * 12f) * 28f : 0f;
                activeSukuna.legL.localEulerAngles = new Vector3(swing, 0f, 0f);
                activeSukuna.legR.localEulerAngles = new Vector3(-swing, 0f, 0f);

                bool chanting = e.worldSlashChantT > 0f || e.phase == ShinjukuPhase.KashimoWaffleFinisher;
                if (e.shrineActive || chanting)
                {
                    if (showHeian && activeSukuna.armL2 != null && activeSukuna.armR2 != null)
                    {
                        // Lower arms maintain Malevolent Shrine / chant mudra, upper arms point forward!
                        activeSukuna.armL2.localEulerAngles = new Vector3(-78f, 46f, -22f);
                        activeSukuna.armR2.localEulerAngles = new Vector3(-78f, -46f, 22f);
                        activeSukuna.armL.localEulerAngles = new Vector3(-86f, 16f, 0f);
                        activeSukuna.armR.localEulerAngles = new Vector3(-86f, -16f, 0f);
                    }
                    else
                    {
                        activeSukuna.armL.localEulerAngles = new Vector3(-76f, 44f, -24f);
                        activeSukuna.armR.localEulerAngles = new Vector3(-76f, -44f, 24f);
                    }
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null)
                    {
                        activeSukuna.handsignGlow.gameObject.SetActive(true);
                        activeSukuna.handsignGlow.localScale = Vector3.one * (0.34f + Mathf.Sin(e.realT * 18f) * 0.10f);
                    }
                }
                else if (e.fugaChargeT > 0f)
                {
                    activeSukuna.armL.localEulerAngles = new Vector3(-88f, 18f, 0f);
                    activeSukuna.armR.localEulerAngles = new Vector3(-88f, -18f, 0f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = new Vector3(-28f, 0f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = new Vector3(-28f, 0f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(true);
                    if (activeSukuna.handsignGlow != null) activeSukuna.handsignGlow.gameObject.SetActive(false);
                }
                else if (e.sukunaAtkAnimT > 0f)
                {
                    activeSukuna.armR.localEulerAngles = new Vector3(-92f, Mathf.Sin(e.sukunaAtkAnimT * 24f) * 45f, 0f);
                    activeSukuna.armL.localEulerAngles = new Vector3(-40f, 0f, 0f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = new Vector3(-48f, 20f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = new Vector3(-68f, -20f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null) activeSukuna.handsignGlow.gameObject.SetActive(false);
                }
                else
                {
                    activeSukuna.armL.localEulerAngles = new Vector3(-swing * 0.6f, 0f, 6f);
                    activeSukuna.armR.localEulerAngles = new Vector3(swing * 0.6f, 0f, -6f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = e.hwbActive ? new Vector3(-78f, 46f, -22f) : new Vector3(swing * 0.4f, 0f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = e.hwbActive ? new Vector3(-78f, -46f, 22f) : new Vector3(-swing * 0.4f, 0f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null)
                    {
                        activeSukuna.handsignGlow.gameObject.SetActive(e.hwbActive);
                        if (e.hwbActive) activeSukuna.handsignGlow.localScale = Vector3.one * (0.28f + Mathf.Sin(e.realT * 14f) * 0.06f);
                    }
                }
                bool sHandsign = e.shrineActive || chanting;
                bool sLowerHandsign = showHeian && (sHandsign || e.hwbActive);
                PoseArticulatedLimbs(activeSukuna, swing, e.realT, e.sukunaAtkAnimT > 0f, 1f - Mathf.Clamp01(e.sukunaAtkAnimT / 0.28f), sHandsign, sLowerHandsign);
            }

            // Massive 3D 10x10 Waffle-Grid Spatial Slash pushing from Sukuna straight through Kashimo!
            if (_waffleGridGo != null)
            {
                bool showWaffle = e.phase == ShinjukuPhase.KashimoWaffleFinisher && e.waffleSlashT >= 1.05f && e.waffleSlashT <= 2.65f;
                _waffleGridGo.SetActive(showWaffle);
                if (showWaffle)
                {
                    float u = Mathf.Clamp01((e.waffleSlashT - 1.05f) / 1.15f);
                    Vector3 from = new Vector3(e.sukunaX, 3.2f, e.sukunaZ);
                    Vector3 to = new Vector3(e.kashimoX, 3.2f, e.kashimoZ);
                    Vector3 dir = (to - from).sqrMagnitude > 0.01f ? (to - from).normalized : Vector3.back;
                    _waffleGridGo.transform.position = Vector3.Lerp(from + dir * 2f, to + dir * 8f, u);
                    _waffleGridGo.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                }
            }
            if (_fpHands != null)
            {
                _fpHands.SetActive(_isFps && isFight);
                if (_fpHands.activeSelf)
                {
                    Transform fpL = _fpHands.transform.Find("FpL");
                    Transform fpR = _fpHands.transform.Find("FpR");
                    if (fpL != null && fpR != null)
                    {
                        if (e.shrineActive)
                        {
                            fpL.localPosition = new Vector3(-0.11f, -0.26f, 0.48f);
                            fpL.localEulerAngles = new Vector3(12f, 52f, -18f);
                            fpR.localPosition = new Vector3(0.11f, -0.26f, 0.48f);
                            fpR.localEulerAngles = new Vector3(12f, -52f, 18f);
                        }
                        else
                        {
                            fpL.localPosition = new Vector3(-0.34f, -0.32f, 0.56f);
                            fpL.localEulerAngles = new Vector3(24f, 22f, -16f);
                            fpR.localPosition = new Vector3(0.34f, -0.32f, 0.56f);
                            fpR.localEulerAngles = new Vector3(24f, -22f, 16f);
                        }
                    }
                }
            }

            // Gojo upright rig OR bisected two-piece corpse!
            if (_gojoRig != null && e.inRuins)
            {
                _gojoRig.root.SetActive(!e.gojoBisected);
                if (!e.gojoBisected)
                {
                    _gojoRig.root.transform.position = new Vector3(e.gojoX, e.gojoY + (e.gojoInvulnT > 0f ? 0.6f + Mathf.Sin(e.realT * 4f) * 0.16f : 0f), e.gojoZ);
                    _gojoRig.root.transform.rotation = Quaternion.Euler(0f, e.gojoYaw * Mathf.Rad2Deg, 0f);
                    _gojoRig.body.localEulerAngles = Vector3.zero;
                    _gojoRig.body.localPosition = Vector3.zero;
                    if (_gojoRig.infinitySphere != null)
                    {
                        _gojoRig.infinitySphere.gameObject.SetActive(e.infinityActive);
                        if (e.infinityActive)
                        {
                            float s = 2.55f + (e.infinityRippleT > 0f ? Mathf.Sin(e.realT * 36f) * 0.18f : Mathf.Sin(e.realT * 3f) * 0.06f);
                            _gojoRig.infinitySphere.localScale = Vector3.one * s;
                        }
                    }
                    if (_gojoRig.auraRing != null)
                    {
                        _gojoRig.auraRing.gameObject.SetActive(e.gojoFallingBlossom);
                        if (e.gojoFallingBlossom)
                            _gojoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 240f, 0f);
                    }
                    if (_gojoRig.fistGlowL != null) _gojoRig.fistGlowL.gameObject.SetActive(e.gojoMeleeBlueActive);
                    if (_gojoRig.fistGlowR != null) _gojoRig.fistGlowR.gameObject.SetActive(e.gojoMeleeBlueActive);
                    float gWalk = e.phase == ShinjukuPhase.Battle ? Mathf.Sin(e.realT * 11f) * 20f : 0f;
                    if (_gojoRig.legL != null) _gojoRig.legL.localEulerAngles = new Vector3(gWalk, 0f, 0f);
                    if (_gojoRig.legR != null) _gojoRig.legR.localEulerAngles = new Vector3(-gWalk, 0f, 0f);
                    if (_gojoRig.armL != null) _gojoRig.armL.localEulerAngles = new Vector3(e.gojoMeleeBlueActive ? -68f : -14f, 0f, 8f);
                    if (_gojoRig.armR != null) _gojoRig.armR.localEulerAngles = new Vector3(e.gojoMeleeBlueActive ? -78f : -18f, 0f, -8f);
                    PoseArticulatedLimbs(_gojoRig, gWalk, e.realT, e.gojoMeleeBlueActive, 0.5f, e.uvActive);
                }
            }
            if (_gojoCorpseGo != null)
            {
                _gojoCorpseGo.SetActive(e.gojoBisected);
                if (e.gojoBisected)
                {
                    _gojoCorpseGo.transform.position = new Vector3(e.gojoCorpseX, 0f, e.gojoCorpseZ);
                    _gojoCorpseGo.transform.rotation = Quaternion.Euler(0f, e.gojoCorpseYaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Kashimo Hajime rig (Aerial Ch.237 diving pose -> upright lightning duel!)
            if (_kashimoRig != null)
            {
                _kashimoRig.root.SetActive(e.kashimoActive);
                if (e.kashimoActive)
                {
                    _kashimoRig.root.transform.position = new Vector3(e.kashimoX, e.kashimoY, e.kashimoZ);
                    _kashimoRig.root.transform.rotation = Quaternion.Euler(0f, e.kashimoYaw * Mathf.Rad2Deg, 0f);
                    if (e.phase == ShinjukuPhase.KashimoIntro && !e.kashimoLanded)
                    {
                        // Diving horizontally headfirst with staff gripped over shoulder (matching manga spread!)
                        _kashimoRig.body.localEulerAngles = new Vector3(54f, 0f, -12f);
                        _kashimoRig.armR.localEulerAngles = new Vector3(-142f, 18f, -26f);
                        _kashimoRig.armL.localEulerAngles = new Vector3(-68f, -12f, 18f);
                        _kashimoRig.legL.localEulerAngles = new Vector3(-48f, 0f, 0f);
                        _kashimoRig.legR.localEulerAngles = new Vector3(32f, 0f, 0f);
                        PoseArticulatedLimbs(_kashimoRig, 36f, e.realT, true, 0.35f, false, false, -38f, -44f);
                    }
                    else
                    {
                        _kashimoRig.body.localEulerAngles = Vector3.zero;
                        float walk = e.phase == ShinjukuPhase.KashimoBattle ? Mathf.Sin(e.realT * 14f) * 28f : 0f;
                        _kashimoRig.legL.localEulerAngles = new Vector3(walk, 0f, 0f);
                        _kashimoRig.legR.localEulerAngles = new Vector3(-walk, 0f, 0f);
                        _kashimoRig.armR.localEulerAngles = new Vector3(e.kashimoAnimT > 0f ? -115f : -36f, 14f, -12f);
                        _kashimoRig.armL.localEulerAngles = new Vector3(-walk * 0.5f, 0f, 10f);
                        PoseArticulatedLimbs(_kashimoRig, walk, e.realT, e.kashimoAnimT > 0f || e.kashimoStaffSwingT > 0f, 0.5f);
                    }
                    if (_kashimoRig.auraRing != null)
                    {
                        _kashimoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * (e.mbaActive ? 420f : 280f), 0f);
                        float morphA = e.mbaActive ? Mathf.Clamp01(e.mbaElapsed / ShinjukuEngine.MBA_DURATION) : 0f;
                        _kashimoRig.auraRing.localScale = Vector3.one * (3.1f + morphA * 1.8f);
                    }
                    // Mythical Beast Amber (幻兽琥珀) Peashooter head swap + recoil + progressive crest morphing!
                    if (_kashimoRig.normalHeadRoot != null) _kashimoRig.normalHeadRoot.gameObject.SetActive(!e.mbaActive);
                    if (_kashimoRig.peashooterHeadRoot != null)
                    {
                        _kashimoRig.peashooterHeadRoot.gameObject.SetActive(e.mbaActive);
                        if (e.mbaActive)
                        {
                            if (e.kashimoSpitAnimT > 0f)
                            {
                                float kick = Mathf.Sin((e.kashimoSpitAnimT / 0.42f) * Mathf.PI);
                                _kashimoRig.peashooterHeadRoot.localScale = new Vector3(1f + kick * 0.14f, 1f + kick * 0.14f, 1f - kick * 0.16f + 0.08f);
                            }
                            else _kashimoRig.peashooterHeadRoot.localScale = Vector3.one;
                            if (_kashimoRig.peashooterMuzzle != null)
                                _kashimoRig.peashooterMuzzle.localScale = Vector3.one * (0.14f + (e.kashimoSpitAnimT > 0f ? 0.12f : Mathf.Sin(e.realT * 24f) * 0.03f));
                        }
                    }
                    if (_kashimoRig.mbaMorphRoot != null)
                    {
                        _kashimoRig.mbaMorphRoot.gameObject.SetActive(e.mbaActive);
                        if (e.mbaActive)
                        {
                            float m = Mathf.Clamp01(e.mbaElapsed / ShinjukuEngine.MBA_DURATION);
                            float grow = 0.55f + m * 0.95f + Mathf.Sin(e.realT * 18f) * 0.04f;
                            _kashimoRig.mbaMorphRoot.localScale = new Vector3(grow, grow * (1f + m * 0.25f), grow);
                            if (_kashimoRig.mbaMat != null)
                            {
                                Color c = Color.Lerp(new Color(0.28f, 0.92f, 1.0f), new Color(0.86f, 0.42f, 1.0f), m);
                                _kashimoRig.mbaMat.SetColor("_EmissionColor", c * (2.0f + m * 2.2f));
                            }
                            _kashimoRig.body.localScale = new Vector3(1f + m * 0.16f, 1f + m * 0.12f, 1f + m * 0.18f);
                            _mbaSparkCd -= dt;
                            if (_mbaSparkCd <= 0f)
                            {
                                _mbaSparkCd = Mathf.Lerp(0.22f, 0.08f, m);
                                _vfx.EmitBurst(new Vector3(e.kashimoX, e.kashimoY + 1.4f, e.kashimoZ), m > 0.5f ? 0xb458ff : 0x58f2ff, 6, 6.5f);
                            }
                        }
                    }
                    if (e.kashimoStaffSwingT > 0f && _kashimoRig.swordPivot != null)
                    {
                        _kashimoRig.swordPivot.localEulerAngles = new Vector3(12f, Mathf.Sin(e.kashimoStaffSwingT * 28f) * 110f, 0f);
                    }
                    else if (_kashimoRig.swordPivot != null)
                    {
                        _kashimoRig.swordPivot.localEulerAngles = new Vector3(12f, 0f, 0f);
                    }
                }
            }

            // Round 3 & Round 4: Yuji, Higuruma, Yuta, Rika, Authentic Mutual Love, HWB & Jacob's Ladder
            bool isR3 = e.IsRound3Phase();
            bool isR4 = e.IsRound4Phase();
            bool isR5 = e.IsRound5Phase();
            bool isR6 = e.IsRound6Phase();
            bool isR7 = e.IsRound7Phase();
            bool isR8 = e.IsRound8Phase();
            bool isR9 = e.IsRound9Phase();
            bool isR11 = e.IsRound11Phase();
            bool isR12 = e.IsRound12Phase();
            if (_todoRig != null)
            {
                bool showT = (isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro || isR11) && e.todoAlive;
                _todoRig.root.SetActive(showT);
                if (showT)
                {
                    _todoRig.root.transform.position = new Vector3(e.todoX, e.todoY, e.todoZ);
                    _todoRig.root.transform.rotation = Quaternion.Euler(0f, e.todoYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.TodoYujiBattle ? Mathf.Sin(e.realT * 12f) * 26f : 0f;
                    _todoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _todoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    // Raise Vibraslap arm dramatically on intro & during clap telegraphs!
                    float lArmX = (e.phase == ShinjukuPhase.TodoYujiIntro || e.todoSwapTeleT > 0f || e.todoAnimT > 0f) ? -142f : -36f;
                    _todoRig.armL.localEulerAngles = new Vector3(lArmX, 12f, 16f);
                    _todoRig.armR.localEulerAngles = new Vector3(e.todoAnimT > 0f ? -112f : (-w * 0.4f), -10f, -10f);
                    PoseArticulatedLimbs(_todoRig, w, e.realT, e.todoAnimT > 0f, 0.5f, false, false, -32f, -26f);
                    if (_todoRig.auraRing != null)
                        _todoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 240f, 0f);
                }
            }
            if (_boogieRingGo != null)
            {
                bool showBr = isR9 && e.todoSwapTeleT > 0f && e.todoAlive;
                _boogieRingGo.SetActive(showBr);
                if (showBr)
                {
                    _boogieRingGo.transform.position = new Vector3(e.todoX, 0.05f, e.todoZ);
                    _boogieRingGo.transform.LookAt(_cam.transform.position);
                    float sc = 1.0f + Mathf.Sin(e.realT * 30f) * 0.25f;
                    _boogieRingGo.transform.localScale = Vector3.one * sc;
                }
            }
            for (int r = 0; r < _cursedRocks.Length; r++)
            {
                if (_cursedRocks[r] == null) continue;
                bool showRk = isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro;
                _cursedRocks[r].SetActive(showRk);
                if (showRk)
                {
                    _cursedRocks[r].transform.position = new Vector3(e.todoRockX[r], 0.05f + Mathf.Sin(e.realT * 3.5f + r * 2f) * 0.08f, e.todoRockZ[r]);
                    _cursedRocks[r].transform.Rotate(0f, 24f * dt, 0f);
                }
            }
            if (_yujoRig != null)
            {
                bool showYujo = (e.phase == ShinjukuPhase.YujoTeaserOutro && e.yujoOutroStage >= 1)
                    || e.IsRound10Phase();
                _yujoRig.root.SetActive(showYujo);
                if (showYujo)
                {
                    _yujoRig.root.transform.position = new Vector3(e.yujoX, 0f, e.yujoZ);
                    float yYaw = e.phase == ShinjukuPhase.YujoTeaserOutro ? 0f : e.yujoYaw * Mathf.Rad2Deg;
                    _yujoRig.root.transform.rotation = Quaternion.Euler(0f, yYaw, 0f);
                    if (_yujoRig.infinitySphere != null)
                    {
                        bool infOn = e.phase == ShinjukuPhase.YujoBattle && e.yujoBurnoutT <= 0f;
                        _yujoRig.infinitySphere.gameObject.SetActive(infOn);
                        if (infOn)
                        {
                            float s = 2.65f + Mathf.Sin(e.realT * 4f) * 0.06f + e.infinityRippleT * 0.35f;
                            _yujoRig.infinitySphere.localScale = Vector3.one * s;
                        }
                    }
                    if (_yujoRig.body != null)
                    {
                        if (e.phase == ShinjukuPhase.YujoCollapseOutro)
                        {
                            float fall = Mathf.Clamp01(e.yujoCollapseT / 0.85f);
                            _yujoRig.body.localEulerAngles = new Vector3(90f * fall, 0f, 0f);
                            _yujoRig.body.localPosition = new Vector3(0f, Mathf.Lerp(0f, -0.18f, fall), Mathf.Lerp(0f, 0.85f, fall));
                        }
                        else if (e.yujoClumsyT > 0f)
                        {
                            _yujoRig.body.localEulerAngles = new Vector3(14f, Mathf.Sin(e.realT * 10f) * 14f, Mathf.Cos(e.realT * 9f) * 12f);
                            _yujoRig.body.localPosition = Vector3.zero;
                        }
                        else if (e.yujoStunT > 0f)
                        {
                            _yujoRig.body.localEulerAngles = new Vector3(-12f, 0f, Mathf.Sin(e.realT * 16f) * 8f);
                            _yujoRig.body.localPosition = Vector3.zero;
                        }
                        else
                        {
                            _yujoRig.body.localEulerAngles = Vector3.zero;
                            _yujoRig.body.localPosition = new Vector3(0f, Mathf.Sin(e.realT * 2.5f) * 0.03f, 0f);
                        }
                    }
                    if (_yujoRig.legL != null && _yujoRig.legR != null)
                    {
                        float w = e.phase == ShinjukuPhase.YujoBattle && e.yujoStunT <= 0f && e.yujoClumsyT <= 0f ? Mathf.Sin(e.realT * 9f) * 20f : 0f;
                        _yujoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                        _yujoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    }
                    if (_yujoRig.armL != null && _yujoRig.armR != null)
                    {
                        float yw = e.phase == ShinjukuPhase.YujoBattle && e.yujoStunT <= 0f && e.yujoClumsyT <= 0f ? Mathf.Sin(e.realT * 9f) * 20f : 0f;
                        bool yHandsign = e.phase == ShinjukuPhase.YujoPurpleClimax || e.yujoClashWarnT > 0f || e.yujoClashActiveT > 0f;
                        if (e.phase == ShinjukuPhase.YujoPurpleClimax)
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-86f, 22f, 0f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-86f, -22f, 0f);
                        }
                        else if (e.yujoClashWarnT > 0f || e.yujoClashActiveT > 0f)
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-78f, 32f, -18f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-78f, -32f, 18f);
                        }
                        else if (e.yujoAnimT > 0f)
                        {
                            _yujoRig.armR.localEulerAngles = new Vector3(-115f, 0f, -10f);
                            _yujoRig.armL.localEulerAngles = new Vector3(-35f, 0f, 10f);
                        }
                        else
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-18f, 0f, 10f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-18f, 0f, -10f);
                        }
                        PoseArticulatedLimbs(_yujoRig, yw, e.realT, e.yujoAnimT > 0f, 0.5f, yHandsign);
                    }
                    if (_yujoRig.auraRing != null)
                        _yujoRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 120f, 0f);
                }
            }
            if (_yujoDomainDomeGo != null)
            {
                bool showDome = e.IsRound10Phase() && e.yujoDomainActive && e.phase != ShinjukuPhase.YujoCollapseOutro;
                _yujoDomainDomeGo.SetActive(showDome);
                if (showDome) _yujoDomainDomeGo.transform.Rotate(0f, 3.5f * dt, 0f);
            }
            if (_inumakiRecorderGo != null)
            {
                bool showRec = e.phase == ShinjukuPhase.YujoPurpleClimax && e.yujoPurpleSeqT < 2.9f;
                _inumakiRecorderGo.SetActive(showRec);
                if (showRec)
                {
                    _inumakiRecorderGo.transform.position = new Vector3(e.yujoRecorderX, 0.25f, e.yujoRecorderZ);
                    _inumakiRecorderGo.transform.LookAt(new Vector3(e.sukunaX, 1.4f, e.sukunaZ));
                }
            }
            if (_yujoPurpleOrbGo != null)
            {
                bool showP = e.phase == ShinjukuPhase.YujoPurpleClimax && e.yujoPurpleStage >= 1;
                _yujoPurpleOrbGo.SetActive(showP);
                if (showP)
                {
                    float t = e.yujoPurpleStage == 1 ? Mathf.Clamp01((e.yujoPurpleSeqT - 1.5f) / 1.6f) : 1f;
                    float travel = e.yujoPurpleStage >= 2 ? Mathf.Clamp01((e.yujoPurpleSeqT - 3.1f) / 0.6f) : 0f;
                    Vector3 start = new Vector3(e.yujoX, 2.2f, e.yujoZ);
                    Vector3 target = new Vector3(e.sukunaX, 1.8f, e.sukunaZ);
                    _yujoPurpleOrbGo.transform.position = Vector3.Lerp(start, target, travel * 0.72f);
                    float sc = e.yujoPurpleStage >= 2 ? Mathf.Lerp(1.8f, 4.6f, travel) : Mathf.Lerp(0.35f, 1.55f, t);
                    _yujoPurpleOrbGo.transform.localScale = Vector3.one * sc;
                }
            }

            // Round 11: Hana Kurusu / Angel, Jacob's Ladder Beam & Floating Stepping Stones
            if (_angelRig != null)
            {
                bool showAng = isR11 && e.angelAlive;
                _angelRig.root.SetActive(showAng);
                if (showAng)
                {
                    _angelRig.root.transform.position = new Vector3(e.angelX, e.angelY, e.angelZ);
                    _angelRig.root.transform.rotation = Quaternion.Euler(0f, e.angelYaw * Mathf.Rad2Deg, 0f);
                    if (_angelRig.body != null)
                    {
                        _angelRig.body.localEulerAngles = e.angelGroundedT > 0f ? new Vector3(24f, 0f, 0f) : new Vector3(8f, 0f, 0f);
                        _angelRig.body.localPosition = new Vector3(0f, Mathf.Sin(e.realT * 3.5f) * 0.08f, 0f);
                    }
                    if (_angelRig.armR != null)
                        _angelRig.armR.localEulerAngles = new Vector3((e.angelLadderWarnT > 0f || e.angelLadderActiveT > 0f) ? -68f : -36f, 8f, -10f);
                    PoseArticulatedLimbs(_angelRig, 0f, e.realT, e.angelLadderActiveT > 0f, 0.45f, false, false, -26f, -34f);
                    if (_angelRig.auraRing != null)
                    {
                        _angelRig.auraRing.gameObject.SetActive(e.angelGroundedT <= 0f);
                        _angelRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 140f, 0f);
                    }
                }
            }
            if (_jacobStonesGo != null)
            {
                bool showStones = e.phase == ShinjukuPhase.AngelBattle && (e.angelLadderActiveT > 0f || e.angelLadderWarnT > 0f || e.angelClimbDashT > 0f);
                _jacobStonesGo.SetActive(showStones);
                if (showStones)
                {
                    _jacobStonesGo.transform.position = new Vector3(e.angelLadderX, 0f, e.angelLadderZ);
                    _jacobStonesGo.transform.Rotate(0f, 18f * dt, 0f);
                }
            }
            // Round 12: Yuji Domain "神秘农家乐", Megumi Shadow Puddle, Nobara Chamber & Blobkuna
            if (_yujiDomainEnvGo != null)
            {
                _yujiDomainEnvGo.SetActive(yujiDomVis);
            }
            if (_megumiPuddleGo != null)
            {
                bool showPud = e.phase == ShinjukuPhase.YujiDomainBattle && (e.r12ShadowWarnT > 0f || e.megumiTrapT > 0f);
                _megumiPuddleGo.SetActive(showPud);
                if (showPud)
                {
                    _megumiPuddleGo.transform.position = new Vector3(e.r12ShadowX, 0.02f, e.r12ShadowZ);
                    float sc = e.megumiTrapT > 0f ? 1.15f : Mathf.Lerp(0.45f, 1.0f, 1f - Mathf.Clamp01(e.r12ShadowWarnT / ShinjukuEngine.R12_SHADOW_PUDDLE_WARN));
                    _megumiPuddleGo.transform.localScale = new Vector3(sc, 1f, sc);
                }
            }
            if (_nobaraChamberGo != null)
            {
                bool showChamber = e.phase == ShinjukuPhase.NobaraResonanceCutscene && e.r12ResonanceStage == 1;
                _nobaraChamberGo.SetActive(showChamber);
                if (showChamber)
                {
                    _nobaraChamberGo.transform.position = new Vector3(140f, 0f, 0f);
                    Transform wall = _nobaraChamberGo.transform.Find("ChamberBackWall");
                    if (wall != null) wall.gameObject.SetActive(true);
                    Transform tbl = _nobaraChamberGo.transform.Find("ChamberTable");
                    if (tbl != null) tbl.gameObject.SetActive(true);
                    Transform rit = _nobaraChamberGo.transform.Find("RitualProp");
                    if (rit != null) rit.gameObject.SetActive(true);
                    Transform flr = _nobaraChamberGo.transform.Find("Cube");
                    if (flr != null) flr.gameObject.SetActive(true);
                    float hitT = Mathf.Clamp01((e.r12ResonanceT - 0.95f) / 0.85f);
                    if (_nobaraChamberRig != null && _nobaraChamberRig.armR != null)
                    {
                        // Swing hammer to right-lower side of face so eyepatch, right eye & smirk stay unobstructed!
                        float swing = hitT < 0.45f ? Mathf.Lerp(-44f, -22f, hitT / 0.45f) : Mathf.Lerp(-22f, -34f, (hitT - 0.45f) / 0.55f);
                        _nobaraChamberRig.armR.localEulerAngles = new Vector3(swing, -24f, -22f);
                        PoseArticulatedLimbs(_nobaraChamberRig, 0f, e.realT, hitT >= 0.35f && hitT <= 0.65f, hitT, false, false, -20f, -32f);
                    }
                    if (_nobaraChamberFlashGo != null)
                        _nobaraChamberFlashGo.SetActive(hitT >= 0.42f);
                }
            }
            if (_resonanceNailsGo != null)
            {
                bool showNails = (e.phase == ShinjukuPhase.NobaraResonanceCutscene && e.r12ResonanceStage >= 2)
                    || (e.phase == ShinjukuPhase.FinaleLastStand && e.phaseT < 1.6f);
                _resonanceNailsGo.SetActive(showNails);
                if (showNails)
                {
                    _resonanceNailsGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    _resonanceNailsGo.transform.Rotate(0f, 60f * dt, 0f);
                }
            }
            if (_blobkunaGo != null)
            {
                bool showBlob = e.phase == ShinjukuPhase.CanonEndingOutro;
                _blobkunaGo.SetActive(showBlob);
                if (showBlob)
                {
                    _blobkunaGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    float shrink = e.r12EndingT > 3.6f ? Mathf.Lerp(1.35f, 0.25f, (e.r12EndingT - 3.6f) / 2.6f) : 1.35f;
                    float pulse = 1f + Mathf.Sin(e.realT * 14f) * 0.08f;
                    _blobkunaGo.transform.localScale = Vector3.one * (shrink * pulse);
                }
            }
            if (_miguelRig != null)
            {
                bool showM = isR7 && e.miguelAlive;
                _miguelRig.root.SetActive(showM);
                if (showM)
                {
                    _miguelRig.root.transform.position = new Vector3(e.miguelX, e.miguelY, e.miguelZ);
                    _miguelRig.root.transform.rotation = Quaternion.Euler(0f, e.miguelYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MiguelLarueBattle && e.miguelStunT <= 0f ? Mathf.Sin(e.realT * (e.miguelPrayerActive ? 16f : 11f)) * 28f : 0f;
                    _miguelRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _miguelRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _miguelRig.armR.localEulerAngles = new Vector3(e.miguelAnimT > 0f ? -118f : (e.miguelPrayerActive ? -65f : -28f), 0f, e.miguelPrayerActive ? -30f : -8f);
                    _miguelRig.armL.localEulerAngles = new Vector3(e.miguelPrayerActive ? -65f : (-w * 0.5f), 0f, e.miguelPrayerActive ? 30f : 8f);
                    PoseArticulatedLimbs(_miguelRig, w, e.realT, e.miguelAnimT > 0f, 0.5f, false, false, -32f, -34f);
                    if (_miguelRig.auraRing != null)
                    {
                        _miguelRig.auraRing.gameObject.SetActive(e.miguelPrayerActive && e.miguelStunT <= 0f);
                        if (_miguelRig.auraRing.gameObject.activeSelf)
                            _miguelRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 180f, 0f);
                    }
                }
            }
            if (_larueRig != null)
            {
                bool showL = isR7 && e.larueAlive;
                _larueRig.root.SetActive(showL);
                if (showL)
                {
                    _larueRig.root.transform.position = new Vector3(e.larueX, e.larueY, e.larueZ);
                    _larueRig.root.transform.rotation = Quaternion.Euler(0f, e.larueYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MiguelLarueBattle ? Mathf.Sin(e.realT * 10f) * 20f : 0f;
                    _larueRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _larueRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _larueRig.armR.localEulerAngles = new Vector3(e.larueHeartPullT > 0f || e.larueHandTeleT > 0f ? -125f : -25f, 0f, -10f);
                    _larueRig.armL.localEulerAngles = new Vector3(e.larueHeartPullT > 0f ? -115f : (-w * 0.4f), 0f, 10f);
                    PoseArticulatedLimbs(_larueRig, w, e.realT, e.larueHeartPullT > 0f || e.larueHandTeleT > 0f, 0.5f);
                    if (_larueRig.auraRing != null)
                    {
                        _larueRig.auraRing.gameObject.SetActive(e.larueHeartPullT > 0f);
                        if (_larueRig.auraRing.gameObject.activeSelf)
                            _larueRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 240f, 0f);
                    }
                }
            }
            if (_larueHandGo != null)
            {
                bool showHand = isR7 && (e.larueHandTeleT > 0f || e.larueHeartPullT > 0f);
                _larueHandGo.SetActive(showHand);
                if (showHand)
                {
                    if (e.larueHandTeleT > 0f)
                    {
                        float h = 1.6f + Mathf.Clamp01(e.larueHandTeleT / 0.65f) * 6.5f;
                        _larueHandGo.transform.position = new Vector3(e.larueHandX, h, e.larueHandZ);
                    }
                    else
                    {
                        _larueHandGo.transform.position = new Vector3(e.larueX, 2.2f + Mathf.Sin(e.realT * 8f) * 0.3f, e.larueZ + 1.8f);
                    }
                    _larueHandGo.transform.LookAt(new Vector3(e.sukunaX, 1.5f, e.sukunaZ));
                }
            }
            if (_chosoRig != null)
            {
                bool showC = isR8 && e.chosoAlive;
                _chosoRig.root.SetActive(showC);
                if (showC)
                {
                    _chosoRig.root.transform.position = new Vector3(e.chosoX, e.chosoY, e.chosoZ);
                    _chosoRig.root.transform.rotation = Quaternion.Euler(0f, e.chosoYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.AwakenedYujiBattle ? Mathf.Sin(e.realT * 10f) * 20f : 0f;
                    _chosoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _chosoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _chosoRig.armR.localEulerAngles = new Vector3(e.chosoBeamTeleT > 0f ? -92f : -28f, 0f, -8f);
                    _chosoRig.armL.localEulerAngles = new Vector3(e.chosoBeamTeleT > 0f ? -92f : (-w * 0.4f), 0f, 8f);
                    PoseArticulatedLimbs(_chosoRig, w, e.realT, e.chosoBeamTeleT > 0f, 0.5f, e.chosoBeamTeleT > 0f);
                    if (_chosoRig.auraRing != null)
                        _chosoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 200f, 0f);
                }
            }
            if (_scissorLineGo != null)
            {
                bool showSc = isR8 && e.yujiScissorTeleT > 0f;
                _scissorLineGo.SetActive(showSc);
                if (showSc)
                {
                    _scissorLineGo.transform.position = new Vector3(e.yujiScissorX, 0.04f, e.yujiScissorZ);
                    _scissorLineGo.transform.rotation = Quaternion.Euler(0f, e.yujiScissorYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_supernovaGo != null)
            {
                bool showSn = isR8 && e.chosoSupernovaTeleT > 0f;
                _supernovaGo.SetActive(showSn);
                if (showSn)
                {
                    _supernovaGo.transform.position = new Vector3(e.chosoSupernovaX, 0.05f, e.chosoSupernovaZ);
                    _supernovaGo.transform.Rotate(0f, 220f * dt, 0f);
                }
            }
            if (_fugaPillarGo != null)
            {
                bool showFp = e.phase == ShinjukuPhase.FugaFurnaceClimax && e.fugaClimaxStage >= 1;
                _fugaPillarGo.SetActive(showFp);
                if (showFp)
                {
                    float pulse = 1.0f + Mathf.Sin(e.realT * 18f) * 0.08f;
                    _fugaPillarGo.transform.position = new Vector3(0f, 0f, -6f);
                    _fugaPillarGo.transform.localScale = new Vector3(pulse, 1f, pulse);
                    _fugaPillarGo.transform.Rotate(0f, 45f * dt, 0f);
                }
            }
            if (_bloodDomeGo != null)
            {
                bool showDome = isR8 && (e.yujiBloodShieldT > 0f || (e.phase == ShinjukuPhase.FugaFurnaceClimax && e.fugaClimaxStage >= 2));
                _bloodDomeGo.SetActive(showDome);
                if (showDome)
                {
                    _bloodDomeGo.transform.position = new Vector3(e.yujiX, 0.05f, e.yujiZ);
                    float dSc = e.phase == ShinjukuPhase.FugaFurnaceClimax ? 1.25f : 0.72f;
                    _bloodDomeGo.transform.localScale = Vector3.one * dSc;
                }
            }
            if (_courtroomGo != null) _courtroomGo.SetActive(e.phase == ShinjukuPhase.DeadlySentencing);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(isR3 || isR4 || isR5 || isR6);
            if (_makiRig != null)
            {
                bool showM = isR5 && e.makiAlive;
                _makiRig.root.SetActive(showM);
                if (showM)
                {
                    _makiRig.root.transform.position = new Vector3(e.makiX, e.makiY, e.makiZ);
                    _makiRig.root.transform.rotation = Quaternion.Euler(0f, e.makiYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MakiBattle ? Mathf.Sin(e.realT * 18f) * 32f : 0f;
                    _makiRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _makiRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _makiRig.armR.localEulerAngles = new Vector3(e.makiAnimT > 0f ? -120f : -36f, 16f, -12f);
                    _makiRig.armL.localEulerAngles = new Vector3(-w * 0.6f, 0f, 12f);
                    PoseArticulatedLimbs(_makiRig, w, e.realT, e.makiAnimT > 0f, 0.5f);
                    if (_makiRig.auraRing != null)
                    {
                        _makiRig.auraRing.gameObject.SetActive(e.makiAirHopT > 0f || e.makiIaiTeleT > 0f);
                        if (_makiRig.auraRing.gameObject.activeSelf) _makiRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 360f, 0f);
                    }
                }
            }
            if (_kusaRig != null)
            {
                bool showK = isR6 && e.kusaAlive;
                _kusaRig.root.SetActive(showK);
                if (showK)
                {
                    _kusaRig.root.transform.position = new Vector3(e.kusaX, e.kusaY, e.kusaZ);
                    _kusaRig.root.transform.rotation = Quaternion.Euler(0f, e.kusaYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.KusakabeBattle && e.kusaDomainBrokenT <= 0f ? Mathf.Sin(e.realT * 11f) * 20f : 0f;
                    _kusaRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _kusaRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _kusaRig.armR.localEulerAngles = new Vector3(e.kusaDomainBrokenT > 0f ? -20f : (e.kusaAnimT > 0f ? -118f : -46f), 20f, -12f);
                    _kusaRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    PoseArticulatedLimbs(_kusaRig, w, e.realT, e.kusaAnimT > 0f, 0.5f);
                    if (_kusaRig.steelBladeRoot != null) _kusaRig.steelBladeRoot.gameObject.SetActive(!e.kusaPhase2Blade);
                    if (_kusaRig.energyBladeRoot != null) _kusaRig.energyBladeRoot.gameObject.SetActive(e.kusaPhase2Blade);
                }
            }
            if (_simpleDomainGo != null)
            {
                bool showSd = isR6 && e.kusaSimpleDomainActive && e.kusaAlive;
                _simpleDomainGo.SetActive(showSd);
                if (showSd)
                {
                    _simpleDomainGo.transform.position = new Vector3(e.kusaX, 0.05f, e.kusaZ);
                    _simpleDomainGo.transform.localScale = new Vector3(e.kusaSimpleDomainR, 1f, e.kusaSimpleDomainR);
                    _simpleDomainGo.transform.Rotate(0f, 18f * dt, 0f);
                }
            }
            if (_xSlashGo != null)
            {
                bool showX = e.phase == ShinjukuPhase.KusakabeXSlashFinisher && e.kusaFinisherT >= 1.05f && e.kusaFinisherT <= 2.25f;
                _xSlashGo.SetActive(showX);
                if (showX)
                {
                    _xSlashGo.transform.position = new Vector3(e.kusaX, 1.55f, e.kusaZ);
                    _xSlashGo.transform.LookAt(_cam.transform.position);
                }
            }
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(isR4 && yutaDomVis);
            if (_hwbSphereGo != null)
            {
                _hwbSphereGo.SetActive(e.hwbActive && isR4);
                if (_hwbSphereGo.activeSelf)
                {
                    _hwbSphereGo.transform.position = new Vector3(e.sukunaX, e.sukunaY, e.sukunaZ);
                    _hwbSphereGo.transform.Rotate(0f, 65f * dt, 0f);
                }
            }
            if (_jacobPillarGo != null)
            {
                bool showJacob = (isR4 && (e.jacobChargeT > 0f || _jacobStrikeFlashT > 0f))
                    || (isR11 && (e.angelLadderWarnT > 0f || e.angelLadderActiveT > 0f));
                _jacobPillarGo.SetActive(showJacob);
                if (showJacob)
                {
                    if (isR11)
                    {
                        _jacobPillarGo.transform.position = new Vector3(e.angelLadderX, 0f, e.angelLadderZ);
                        float pulse = e.angelLadderActiveT > 0f ? 1.55f : (0.55f + (1f - Mathf.Clamp01(e.angelLadderWarnT / ShinjukuEngine.ANGEL_LADDER_WARN)) * 0.45f);
                        _jacobPillarGo.transform.localScale = new Vector3(pulse, 1.25f, pulse);
                    }
                    else
                    {
                        _jacobPillarGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                        float pulse = _jacobStrikeFlashT > 0f ? 1.45f : (0.55f + (1f - Mathf.Clamp01(e.jacobChargeT / ShinjukuEngine.JACOB_LADDER_CHARGE)) * 0.55f);
                        _jacobPillarGo.transform.localScale = new Vector3(pulse, 1f, pulse);
                    }
                }
            }
            if (_yujiRig != null)
            {
                bool showY = (isR3 || isR4 || isR8 || isR11 || (isR12 && e.phase != ShinjukuPhase.IfEndingOutro) || (isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro) || (e.phase == ShinjukuPhase.YujiReturnBlackFlash && e.r7FinisherHitDone)) && e.yujiAlive;
                _yujiRig.root.SetActive(showY);
                if (showY)
                {
                    _yujiRig.root.transform.position = new Vector3(e.yujiX, e.yujiY, e.yujiZ);
                    _yujiRig.root.transform.rotation = Quaternion.Euler(0f, e.yujiYaw * Mathf.Rad2Deg, 0f);
                    float w = (e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand) ? Mathf.Sin(e.realT * 13f) * 28f : 0f;
                    _yujiRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _yujiRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _yujiRig.armR.localEulerAngles = new Vector3(e.yujiAnimT > 0f ? -110f : -28f, 0f, -10f);
                    _yujiRig.armL.localEulerAngles = new Vector3(e.yujiBeamTeleT > 0f ? -92f : (-w * 0.5f), e.yujiBeamTeleT > 0f ? 28f : 0f, 10f);
                    PoseArticulatedLimbs(_yujiRig, w, e.realT, e.yujiAnimT > 0f, 0.5f, e.yujiBeamTeleT > 0f, false, -32f, -34f);
                    if (_yujiRig.auraRing != null)
                    {
                        _yujiRig.auraRing.gameObject.SetActive(e.yujiPhase2);
                        if (e.yujiPhase2) _yujiRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 260f, 0f);
                    }
                }
            }
            if (_yutaRig != null)
            {
                bool showYuta = isR4 && e.yutaAlive;
                _yutaRig.root.SetActive(showYuta);
                if (showYuta)
                {
                    _yutaRig.root.transform.position = new Vector3(e.yutaX, e.yutaY, e.yutaZ);
                    _yutaRig.root.transform.rotation = Quaternion.Euler(0f, e.yutaYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.YutaYujiBattle ? Mathf.Sin(e.realT * 12f) * 24f : 0f;
                    _yutaRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _yutaRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _yutaRig.armR.localEulerAngles = new Vector3(e.yutaAnimT > 0f ? -115f : -32f, 10f, -10f);
                    _yutaRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    PoseArticulatedLimbs(_yutaRig, w, e.realT, e.yutaAnimT > 0f, 0.5f);
                    if (_yutaRig.auraRing != null) _yutaRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 220f, 0f);
                }
            }
            if (_rikaRig != null)
            {
                bool showRika = isR4 && e.rikaActive;
                _rikaRig.root.SetActive(showRika);
                if (showRika)
                {
                    float hover = Mathf.Sin(e.realT * 3.8f) * 0.25f;
                    _rikaRig.root.transform.position = new Vector3(e.rikaX, e.rikaY + hover, e.rikaZ);
                    _rikaRig.root.transform.rotation = Quaternion.Euler(0f, e.rikaYaw * Mathf.Rad2Deg, 0f);
                    float sc = e.rikaAnimT > 0f ? 1.12f : 1.0f;
                    _rikaRig.body.localScale = Vector3.one * sc;
                    if (_rikaRig.auraRing != null) _rikaRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 200f, 0f);
                }
            }
            if (_higuRig != null)
            {
                bool showH = isR3 && e.higurumaAlive;
                _higuRig.root.SetActive(showH);
                if (showH)
                {
                    _higuRig.root.transform.position = new Vector3(e.higuX, e.higuY, e.higuZ);
                    _higuRig.root.transform.rotation = Quaternion.Euler(0f, e.higuYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.YujiHigurumaBattle ? Mathf.Sin(e.realT * 10f) * 22f : 0f;
                    _higuRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _higuRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _higuRig.armR.localEulerAngles = new Vector3(e.higuAnimT > 0f ? -118f : (e.higuSwordTeleT > 0f ? -135f : -22f), 0f, -8f);
                    _higuRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    PoseArticulatedLimbs(_higuRig, w, e.realT, e.higuAnimT > 0f || e.higuSwordTeleT > 0f, 0.5f);
                    if (_higuRig.gavelRoot != null)
                    {
                        _higuRig.gavelRoot.gameObject.SetActive(!e.higuExecSwordActive);
                        _higuRig.gavelRoot.localScale = e.higuGavelSlamT > 0f ? Vector3.one * 2.6f : Vector3.one;
                    }
                    if (_higuRig.execSwordRoot != null)
                        _higuRig.execSwordRoot.gameObject.SetActive(e.higuExecSwordActive);
                    if (_higuRig.infinitySphere != null)
                        _higuRig.infinitySphere.gameObject.SetActive(e.higuDomainAmpT > 0f);
                }
            }
            if (_lockReticleGo != null)
            {
                bool showRet = ((e.phase == ShinjukuPhase.YujiHigurumaBattle && (e.yujiAlive || e.higurumaAlive))
                    || (e.phase == ShinjukuPhase.YutaYujiBattle && (e.yujiAlive || e.yutaAlive))
                    || (e.phase == ShinjukuPhase.MakiBattle && e.makiAlive && e.makiStealthT <= 0f)
                    || (e.phase == ShinjukuPhase.KusakabeBattle && e.kusaAlive)
                    || (e.phase == ShinjukuPhase.MiguelLarueBattle && (e.miguelAlive || e.larueAlive))
                    || (e.phase == ShinjukuPhase.AwakenedYujiBattle && (e.yujiAlive || e.chosoAlive))
                    || (e.phase == ShinjukuPhase.TodoYujiBattle && (e.yujiAlive || e.todoAlive))
            || (e.phase == ShinjukuPhase.YujoBattle && e.yujoAlive)) && e.lockOn;
                _lockReticleGo.SetActive(showRet);
                if (showRet)
                {
                    float rx = e.ActiveEnemyX(), rz = e.ActiveEnemyZ();
                    _lockReticleGo.transform.position = new Vector3(rx, 2.55f + Mathf.Sin(e.realT * 6f) * 0.14f, rz);
                    _lockReticleGo.transform.Rotate(0f, 140f * dt, 0f);
                }
            }

            // Mahoraga rig + independently rotating Dharma Wheel!
            if (_mahoRig != null)
            {
                _mahoRig.root.SetActive(e.mahoAlive);
                if (e.mahoAlive)
                {
                    _mahoRig.root.transform.position = new Vector3(e.mahoX, e.mahoY, e.mahoZ);
                    _mahoRig.root.transform.rotation = Quaternion.Euler(0f, e.mahoYaw * Mathf.Rad2Deg, 0f);
                    float targetA = e.adaptWheelStep * 45f;
                    _mahoRig.wheelCurrentAngle = Mathf.Lerp(_mahoRig.wheelCurrentAngle, targetA, Mathf.Clamp01(dt * 8f));
                    _mahoRig.wheelPivot.localEulerAngles = new Vector3(0f, _mahoRig.wheelCurrentAngle, 0f);
                    _mahoRig.armR.localEulerAngles = new Vector3(e.mahoAnimT > 0f ? -115f : -28f, 0f, -8f);
                    float walk = Mathf.Sin(e.realT * 10f) * 20f;
                    _mahoRig.legL.localEulerAngles = new Vector3(walk, 0f, 0f);
                    _mahoRig.legR.localEulerAngles = new Vector3(-walk, 0f, 0f);
                    PoseArticulatedLimbs(_mahoRig, walk, e.realT, e.mahoAnimT > 0f, 0.5f);
                }
            }

            // Agito rig + emerald healing tether to Sukuna
            if (_agitoRig != null)
            {
                _agitoRig.root.SetActive(e.agitoAlive);
                if (e.agitoAlive)
                {
                    _agitoRig.root.transform.position = new Vector3(e.agitoX, e.agitoY + 0.5f + Mathf.Sin(e.realT * 6f) * 0.25f, e.agitoZ);
                    _agitoRig.root.transform.rotation = Quaternion.Euler(0f, e.agitoYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_healTetherLr != null)
            {
                bool showHeal = e.agitoAlive && !e.finaleLocked1Pct && e.sukunaHp < e.sukunaMaxHp;
                _healTetherLr.enabled = showHeal;
                if (showHeal)
                {
                    _healTetherLr.SetPosition(0, new Vector3(e.agitoX, e.agitoY + 1.5f, e.agitoZ));
                    _healTetherLr.SetPosition(1, new Vector3(e.sukunaX, e.sukunaY + 1.2f, e.sukunaZ));
                }
            }

            // Sync Orbs (Blue / Red / Special Blue / Special Red / MBA Peashooter Lightning Orb) — zero-GC pooled by kind!
            _aliveIdsScratch.Clear();
            for (int i = 0; i < e.orbs.Count; i++)
            {
                ShinjukuOrb o = e.orbs[i]; _aliveIdsScratch.Add(o.id);
                if (!_orbViews.TryGetValue(o.id, out GameObject go))
                {
                    string orbKey = o.type == "lightning_orb"
                        ? "lightning_orb"
                        : (((o.type == "blue" || o.type == "special_blue") ? "blue" : "red") + (o.neverExpires ? "_perm" : ""));
                    if (_orbPools.TryGetValue(orbKey, out Stack<GameObject> pool) && pool.Count > 0)
                    {
                        go = pool.Pop();
                        if (go != null)
                        {
                            go.transform.localRotation = Quaternion.identity;
                            go.SetActive(true);
                        }
                    }
                    if (go == null)
                    {
                        if (o.type == "lightning_orb")
                        {
                            go = new GameObject("Orb_lightning_orb");
                            go.transform.SetParent(_root.transform, false);
                            ProceduralMeshes.AttachMesh(go.transform, "Core",
                                ProceduralMeshes.GetSmoothSphere(18, 12), Vector3.zero, Vector3.one * 0.62f,
                                ProceduralMaterials.Unlit(0xe8ffff, 4.0f), default, false);
                            Shader std = ProceduralMaterials.GetShader("Standard");
                            Material outerM = new Material(std);
                            outerM.SetFloat("_Mode", 3f);
                            outerM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                            outerM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                            outerM.SetInt("_ZWrite", 0);
                            outerM.EnableKeyword("_ALPHABLEND_ON");
                            outerM.EnableKeyword("_EMISSION");
                            outerM.renderQueue = 3060;
                            outerM.color = new Color(0.22f, 0.91f, 1.0f, 0.48f);
                            outerM.SetColor("_EmissionColor", new Color(0.32f, 0.95f, 1.0f) * 2.2f);
                            ProceduralMeshes.AttachMesh(go.transform, "Shell",
                                ProceduralMeshes.GetSmoothSphere(18, 12), Vector3.zero, Vector3.one,
                                outerM, default, false);
                            for (int hi = 0; hi < 2; hi++)
                            {
                                GameObject ringQ = GameObject.CreatePrimitive(PrimitiveType.Quad);
                                Destroy(ringQ.GetComponent<Collider>());
                                ringQ.transform.SetParent(go.transform, false);
                                ringQ.transform.localEulerAngles = hi == 0 ? new Vector3(38f, 0f, 22f) : new Vector3(-42f, 68f, 0f);
                                ringQ.transform.localScale = Vector3.one * 1.95f;
                                Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                                rm.SetColor("_Color", hi == 0 ? new Color(0.28f, 0.94f, 1f) : new Color(0.85f, 0.98f, 1f));
                                rm.SetColor("_InnerColor", Color.white);
                                ringQ.GetComponent<Renderer>().sharedMaterial = rm;
                                ringQ.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                            }
                        }
                        else
                        {
                            int hex = (o.type == "blue" || o.type == "special_blue") ? 0x2299ff : 0xff2634;
                            go = ProceduralMeshes.AttachMesh(_root.transform, "Orb_" + orbKey,
                                ProceduralMeshes.GetSmoothSphere(22, 14), Vector3.zero, Vector3.one * (o.r * 2f),
                                ProceduralMaterials.Unlit(hex, o.neverExpires ? 3.2f : 2.5f), default, false);
                        }
                    }
                    _orbViews[o.id] = go;
                    _orbViewKinds[o.id] = orbKey;
                }
                float pulse = 1f + Mathf.Sin(e.realT * 14f + o.id) * 0.10f;
                go.transform.position = new Vector3(o.x, o.y, o.z);
                go.transform.localScale = Vector3.one * (o.r * 2f * pulse);
                if (o.type == "lightning_orb")
                {
                    go.transform.Rotate(320f * dt, 480f * dt, 210f * dt);
                    if (UnityEngine.Random.value < dt * 20f)
                        _vfx.EmitBurst(go.transform.position, 0x7ef6ff, 2, 3.5f);
                }
            }
            RecycleOrbsByKind(_aliveIdsScratch);

            // Sync Slashes (Dismantle invisible shimmering blade / Fuga flaming arrow)
            _aliveIdsScratch.Clear();
            for (int i = 0; i < e.slashes.Count; i++)
            {
                ShinjukuSlash sl = e.slashes[i]; _aliveIdsScratch.Add(sl.id);
                if (!_slashViews.TryGetValue(sl.id, out GameObject go))
                {
                    if (_slashPool.Count > 0)
                    {
                        go = _slashPool.Pop();
                        if (go != null) go.SetActive(true);
                    }
                    if (go == null)
                    {
                        go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(_root.transform, false);
                    }
                    if (sl.type == "fuga_arrow")
                    {
                        go.transform.localScale = new Vector3(0.45f, 0.45f, 4.2f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xffaa22, 3.6f);
                    }
                    else
                    {
                        go.transform.localScale = new Vector3(2.24f, 0.12f, 0.52f); // -30% Dismantle width
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xeef6ff, 2.8f);
                    }
                    go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    _slashViews[sl.id] = go;
                }
                go.transform.position = new Vector3(sl.x, sl.y, sl.z);
                go.transform.eulerAngles = new Vector3(0f, sl.yaw * Mathf.Rad2Deg, sl.type == "dismantle" ? (sl.id % 2 == 0 ? 18f : -22f) : 0f);
            }
            RecycleViews(_slashViews, _aliveIdsScratch, _slashPool, MAX_SLASH_POOL);
        }

        private void SyncMarvelVisuals(float dt)
        {
            ShinjukuEngine e = _engine;
            bool showPhoneRoom = e.phase == ShinjukuPhase.MarvelPhoneCutscene && e.marvelCutsceneStage < 2;
            ApplyShinjukuLighting(true, e.bossSukunaShrineActive, false, false, false, e.marvelDomainActive);

            // Hide R1-12 cast cleanly
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(!showPhoneRoom);
            if (_sukunaRig != null) _sukunaRig.root.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_yujiRig != null) _yujiRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_miguelRig != null) _miguelRig.root.SetActive(false);
            if (_larueRig != null) _larueRig.root.SetActive(false);
            if (_chosoRig != null) _chosoRig.root.SetActive(false);
            if (_todoRig != null) _todoRig.root.SetActive(false);
            if (_yujoRig != null) _yujoRig.root.SetActive(false);
            if (_angelRig != null) _angelRig.root.SetActive(false);
            if (_yujiDomainEnvGo != null) _yujiDomainEnvGo.SetActive(false);
            if (_megumiPuddleGo != null) _megumiPuddleGo.SetActive(false);
            if (_nobaraChamberGo != null) _nobaraChamberGo.SetActive(false);
            if (_resonanceNailsGo != null) _resonanceNailsGo.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_yujoDomainDomeGo != null) _yujoDomainDomeGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_fpHands != null) _fpHands.SetActive(false);
            if (_healTetherLr != null) _healTetherLr.enabled = false;
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            if (_lockReticleGo != null)
            {
                bool showRet = e.phase == ShinjukuPhase.MarvelBattle && e.lockOn;
                _lockReticleGo.SetActive(showRet);
                if (showRet)
                {
                    _lockReticleGo.transform.position = new Vector3(e.bossSukunaX, 2.75f + Mathf.Sin(e.realT * 6f) * 0.14f, e.bossSukunaZ);
                    _lockReticleGo.transform.Rotate(0f, 140f * dt, 0f);
                }
            }

            // Phone cutscene room (240, 0, 0)
            if (_phoneRoomGo != null)
            {
                _phoneRoomGo.SetActive(showPhoneRoom);
                if (showPhoneRoom)
                {
                    if (_phonePropPivot != null)
                    {
                        float buzz = e.marvelCutsceneStage == 1 ? Mathf.Sin(e.realT * 42f) * 0.015f : 0f;
                        _phonePropPivot.localPosition = new Vector3(buzz, 1.24f, 0.62f);
                    }
                    PoseArticulatedLimbs(_phoneRoomSpidey, 0f, e.realT, false, 0f, false, false, -38f, -42f);
                }
            }

            // 67 Restaurant Domain
            if (_restaurant67Go != null) _restaurant67Go.SetActive(e.marvelDomainActive);

            // Player: Fat Spider-Man <-> Clown Form during [Q] 流逝凄惨庭
            bool showPlayer = !showPhoneRoom && !(_isFps && e.phase == ShinjukuPhase.MarvelBattle);
            ShinjukuCharRig pRig = e.spideyClownForm ? _clownSpideyRig : _fatSpideyRig;
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(showPlayer && !e.spideyClownForm);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(showPlayer && e.spideyClownForm);
            if (pRig != null && showPlayer)
            {
                pRig.root.transform.position = new Vector3(e.spideyX, e.spideyY, e.spideyZ);
                pRig.root.transform.rotation = Quaternion.Euler(0f, e.spideyYaw * Mathf.Rad2Deg, 0f);
                float mv = GameMath.Hypot(e.spideyVx, e.spideyVz);
                float sw = mv > 0.5f ? Mathf.Sin(e.realT * 13f) * 28f : 0f;
                pRig.legL.localEulerAngles = new Vector3(sw, 0f, 0f);
                pRig.legR.localEulerAngles = new Vector3(-sw, 0f, 0f);
                if (e.spideyAtkAnimT > 0f)
                {
                    float swingA = Mathf.Sin((e.spideyAtkAnimT / 0.28f) * Mathf.PI) * 95f;
                    pRig.armR.localEulerAngles = new Vector3(-86f, -35f + swingA, 0f);
                    pRig.armL.localEulerAngles = new Vector3(-30f, 12f, 14f);
                }
                else
                {
                    pRig.armR.localEulerAngles = new Vector3(-22f, -18f, -12f);
                    pRig.armL.localEulerAngles = new Vector3(-sw * 0.5f, 0f, 14f);
                }
                PoseArticulatedLimbs(pRig, sw, e.realT, e.spideyAtkAnimT > 0f, 1f - Mathf.Clamp01(e.spideyAtkAnimT / 0.28f), false, false, -26f, -34f);
            }

            // Boss Ultimate Sukuna (reuses 4-Armed Heian Rig) or Crying Sludge Form (宿坨)
            if (_heianRig != null)
            {
                bool showBoss = !showPhoneRoom && !e.bossSukunaSludgeForm;
                _heianRig.root.SetActive(showBoss);
                if (showBoss)
                {
                    _heianRig.root.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY, e.bossSukunaZ);
                    _heianRig.root.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    float bw = e.marvelAntManT > 0f ? Mathf.Sin(e.realT * 28f) * 8f : Mathf.Sin(e.realT * 8f) * 18f;
                    _heianRig.legL.localEulerAngles = new Vector3(bw, 0f, 0f);
                    _heianRig.legR.localEulerAngles = new Vector3(-bw, 0f, 0f);
                    if (e.bossSukunaShrineActive || e.bossSukunaWorldSlashChantT > 0f)
                    {
                        _heianRig.armL.localEulerAngles = new Vector3(-84f, 20f, 0f);
                        _heianRig.armR.localEulerAngles = new Vector3(-84f, -20f, 0f);
                        if (_heianRig.armL2 != null) _heianRig.armL2.localEulerAngles = new Vector3(-78f, 44f, -22f);
                        if (_heianRig.armR2 != null) _heianRig.armR2.localEulerAngles = new Vector3(-78f, -44f, 22f);
                    }
                    else
                    {
                        float bAtk = e.bossSukunaAtkAnimT > 0f ? -98f : -26f;
                        _heianRig.armR.localEulerAngles = new Vector3(bAtk, 0f, -8f);
                        _heianRig.armL.localEulerAngles = new Vector3(-bw * 0.5f, 0f, 8f);
                        if (_heianRig.armL2 != null) _heianRig.armL2.localEulerAngles = new Vector3(bw * 0.4f, 0f, 14f);
                        if (_heianRig.armR2 != null) _heianRig.armR2.localEulerAngles = new Vector3(-bw * 0.4f, 0f, -14f);
                    }
                    bool bHs = e.bossSukunaShrineActive || e.bossSukunaWorldSlashChantT > 0f;
                    PoseArticulatedLimbs(_heianRig, bw, e.realT, e.bossSukunaAtkAnimT > 0f, 0.5f, bHs, bHs);
                }
            }
            if (_shrineGo != null)
            {
                _shrineGo.SetActive(!showPhoneRoom && e.bossSukunaShrineActive);
                if (e.bossSukunaShrineActive)
                    _shrineGo.transform.position = new Vector3(e.bossSukunaX, 0f, e.bossSukunaZ - 5.5f);
            }
            if (_blobkunaGo != null)
            {
                bool showSludge = !showPhoneRoom && e.bossSukunaSludgeForm;
                _blobkunaGo.SetActive(showSludge);
                if (showSludge)
                {
                    _blobkunaGo.transform.position = new Vector3(e.bossSukunaX, 0f, e.bossSukunaZ);
                    float pulse = 1f + Mathf.Sin(e.realT * 12f) * 0.09f;
                    _blobkunaGo.transform.localScale = Vector3.one * (1.65f * pulse);
                }
                if (_cryTearsGo != null)
                {
                    _cryTearsGo.SetActive(showSludge);
                    if (showSludge)
                    {
                        _cryTearsGo.transform.position = new Vector3(e.bossSukunaX, 0.05f, e.bossSukunaZ);
                        _cryTearsGo.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    }
                }
            }

            // Poop-yellow splatter on Boss Sukuna's face during [Q] 流逝凄惨庭
            if (_poopFaceGo != null)
            {
                bool showPoop = !showPhoneRoom && e.marvelPoopFaceActive && !e.bossSukunaSludgeForm;
                _poopFaceGo.SetActive(showPoop);
                if (showPoop)
                {
                    if (_heianRig != null && _heianRig.head != null)
                    {
                        _poopFaceGo.transform.position = _heianRig.head.position + _heianRig.head.forward * 0.16f;
                        _poopFaceGo.transform.rotation = _heianRig.head.rotation;
                    }
                    else
                    {
                        Quaternion rot = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                        _poopFaceGo.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY + 1.62f, e.bossSukunaZ) + rot * new Vector3(0f, 0f, 0.14f);
                        _poopFaceGo.transform.rotation = rot;
                    }
                }
            }

            // White spider-web wrap overlay on Boss Sukuna
            if (_webWrapGo != null)
            {
                bool showWeb = !showPhoneRoom && e.marvelSukunaWebT > 0f && !e.bossSukunaSludgeForm;
                _webWrapGo.SetActive(showWeb);
                if (showWeb)
                {
                    _webWrapGo.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY, e.bossSukunaZ);
                    _webWrapGo.transform.Rotate(0f, 24f * dt, 0f);
                }
            }

            // Summons: Dog Guard & Bald Military Narrator
            if (_dogGuardRig != null)
            {
                _dogGuardRig.root.SetActive(!showPhoneRoom && e.dogGuardAlive);
                if (e.dogGuardAlive)
                {
                    _dogGuardRig.root.transform.position = new Vector3(e.dogGuardX, 0f, e.dogGuardZ);
                    _dogGuardRig.root.transform.rotation = Quaternion.Euler(0f, e.dogGuardYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 14f) * 28f;
                    _dogGuardRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _dogGuardRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _dogGuardRig.armR.localEulerAngles = new Vector3(-80f, 0f, 0f);
                    PoseArticulatedLimbs(_dogGuardRig, w, e.realT, true, 0.5f);
                }
            }
            if (_narratorRig != null)
            {
                _narratorRig.root.SetActive(!showPhoneRoom && e.narratorAlive);
                if (e.narratorAlive)
                {
                    _narratorRig.root.transform.position = new Vector3(e.narratorX, 0f, e.narratorZ);
                    _narratorRig.root.transform.rotation = Quaternion.Euler(0f, e.narratorYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 14f + 1.5f) * 28f;
                    _narratorRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _narratorRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _narratorRig.armR.localEulerAngles = new Vector3(-86f, 0f, 0f);
                    PoseArticulatedLimbs(_narratorRig, w, e.realT, true, 0.5f);
                }
            }

            // Summon: [F] MJ! Spider-Man ally
            if (_mjSpideyRig != null)
            {
                _mjSpideyRig.root.SetActive(!showPhoneRoom && e.mjSpideyAlive);
                if (e.mjSpideyAlive)
                {
                    _mjSpideyRig.root.transform.position = new Vector3(e.mjSpideyX, 0f, e.mjSpideyZ);
                    _mjSpideyRig.root.transform.rotation = Quaternion.Euler(0f, e.mjSpideyYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 18f) * 32f;
                    _mjSpideyRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _mjSpideyRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _mjSpideyRig.armR.localEulerAngles = new Vector3(e.mjSpideyAnimT > 0f ? -115f : -45f, 0f, 0f);
                    PoseArticulatedLimbs(_mjSpideyRig, w, e.realT, e.mjSpideyAnimT > 0f, 0.5f);
                }
            }

            // Ant-Man popping out on Boss Sukuna after 5s root!
            if (_antManRig != null)
            {
                bool showAnt = !showPhoneRoom && e.marvelAntManAppearT > 0f && !e.bossSukunaSludgeForm;
                _antManRig.root.SetActive(showAnt);
                if (showAnt)
                {
                    float u = 1f - Mathf.Clamp01(e.marvelAntManAppearT / ShinjukuEngine.ANTMAN_APPEAR_VISUAL_DUR);
                    float sc = u < 0.25f ? Mathf.Lerp(0.15f, 0.95f, u / 0.25f) : (u > 0.72f ? Mathf.Lerp(0.95f, 0.05f, (u - 0.72f) / 0.28f) : 0.95f);
                    _antManRig.root.transform.position = new Vector3(e.bossSukunaX + 0.55f, e.bossSukunaY + 1.55f + u * 0.85f, e.bossSukunaZ + 0.35f);
                    _antManRig.root.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    _antManRig.root.transform.localScale = Vector3.one * sc;
                }
            }

            // White-sock raccoons charging toward Boss Sukuna!
            for (int rc = 0; rc < _raccoonPool.Length; rc++)
            {
                GameObject rGo = _raccoonPool[rc];
                if (rGo == null) continue;
                bool active = !showPhoneRoom && rc < e.marvelRaccoons.Count;
                rGo.SetActive(active);
                if (active)
                {
                    MarvelRaccoon m = e.marvelRaccoons[rc];
                    float hop = Mathf.Abs(Mathf.Sin(e.realT * 22f + rc * 1.1f)) * 0.35f;
                    rGo.transform.position = new Vector3(m.x, hop, m.z);
                    rGo.transform.rotation = Quaternion.Euler(0f, m.yaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Flying white spider web shots (pooled zero-GC)
            _aliveIdsScratch.Clear();
            for (int i = 0; i < e.marvelWebShots.Count; i++)
            {
                MarvelWebShot ws = e.marvelWebShots[i];
                _aliveIdsScratch.Add(ws.id);
                if (!_webShotViews.TryGetValue(ws.id, out GameObject wGo) || wGo == null)
                {
                    if (_webShotPool.Count > 0)
                    {
                        wGo = _webShotPool.Pop();
                        if (wGo != null) wGo.SetActive(true);
                    }
                    if (wGo == null)
                    {
                        wGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Destroy(wGo.GetComponent<Collider>());
                        wGo.transform.SetParent(_root.transform, false);
                        wGo.transform.localScale = new Vector3(0.45f, 0.45f, 1.35f);
                        wGo.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xfafcff, 2.8f);
                        wGo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    _webShotViews[ws.id] = wGo;
                }
                wGo.transform.position = new Vector3(ws.x, ws.y, ws.z);
                wGo.transform.rotation = Quaternion.Euler(0f, Mathf.Atan2(ws.vx, ws.vz) * Mathf.Rad2Deg, 0f);
            }
            RecycleViews(_webShotViews, _aliveIdsScratch, _webShotPool, MAX_WEB_POOL);

            // Boss Mahoraga & Agito
            if (_mahoRig != null)
            {
                _mahoRig.root.SetActive(!showPhoneRoom && e.bossMahoAlive);
                if (e.bossMahoAlive)
                {
                    _mahoRig.root.transform.position = new Vector3(e.bossMahoX, 0f, e.bossMahoZ);
                    _mahoRig.root.transform.rotation = Quaternion.Euler(0f, e.bossMahoYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_agitoRig != null)
            {
                _agitoRig.root.SetActive(!showPhoneRoom && e.bossAgitoAlive);
                if (e.bossAgitoAlive)
                {
                    _agitoRig.root.transform.position = new Vector3(e.bossAgitoX, 0.45f, e.bossAgitoZ);
                    _agitoRig.root.transform.rotation = Quaternion.Euler(0f, e.bossAgitoYaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Boss Sukuna flying slashes / Fuga / World Slash
            _aliveIdsScratch.Clear();
            for (int i = 0; i < e.slashes.Count; i++)
            {
                ShinjukuSlash sl = e.slashes[i]; _aliveIdsScratch.Add(sl.id);
                if (!_slashViews.TryGetValue(sl.id, out GameObject go))
                {
                    if (_slashPool.Count > 0) { go = _slashPool.Pop(); if (go != null) go.SetActive(true); }
                    if (go == null)
                    {
                        go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(_root.transform, false);
                    }
                    if (sl.type == "boss_fuga")
                    {
                        go.transform.localScale = new Vector3(0.95f, 0.95f, 4.4f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xff8818, 3.6f);
                    }
                    else if (sl.type == "boss_world_slash")
                    {
                        go.transform.localScale = new Vector3(4.2f, 0.24f, 0.72f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xffffff, 3.8f);
                    }
                    else
                    {
                        go.transform.localScale = new Vector3(2.24f, 0.14f, 0.52f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xff4252, 2.8f);
                    }
                    go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    _slashViews[sl.id] = go;
                }
                go.transform.position = new Vector3(sl.x, sl.y, sl.z);
                go.transform.eulerAngles = new Vector3(0f, sl.yaw * Mathf.Rad2Deg, 0f);
            }
            RecycleViews(_slashViews, _aliveIdsScratch, _slashPool, MAX_SLASH_POOL);
        }

    }
}
