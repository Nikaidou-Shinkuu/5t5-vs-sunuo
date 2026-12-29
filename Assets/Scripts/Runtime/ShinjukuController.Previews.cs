// Partial module of ShinjukuController: chapter select previews & cast showcase.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WarGod.Core;

namespace WarGod.Runtime
{
    public partial class ShinjukuController : MonoBehaviour
    {
        public void EnterYujiHigurumaPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(3);
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_xSlashGo != null) _xSlashGo.SetActive(false);
            _jacobStrikeFlashT = 0f;
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            _engine.StartYujiHigurumaPreview();
            ResetRunTrackers(3, false);
            ApplyShinjukuLighting(true, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYutaYujiPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(4);
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            _jacobStrikeFlashT = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_xSlashGo != null) _xSlashGo.SetActive(false);
            if (_miguelRig != null) _miguelRig.root.SetActive(false);
            if (_larueRig != null) _larueRig.root.SetActive(false);
            if (_chosoRig != null) _chosoRig.root.SetActive(false);
            if (_larueHandGo != null) _larueHandGo.SetActive(false);
            if (_scissorLineGo != null) _scissorLineGo.SetActive(false);
            if (_supernovaGo != null) _supernovaGo.SetActive(false);
            if (_fugaPillarGo != null) _fugaPillarGo.SetActive(false);
            if (_bloodDomeGo != null) _bloodDomeGo.SetActive(false);
            if (_todoRig != null) _todoRig.root.SetActive(false);
            if (_yujoRig != null) _yujoRig.root.SetActive(false);
            if (_boogieRingGo != null) _boogieRingGo.SetActive(false);
            if (_yujoDomainDomeGo != null) _yujoDomainDomeGo.SetActive(false);
            if (_angelRig != null) _angelRig.root.SetActive(false);
            if (_nobaraChamberGo != null) _nobaraChamberGo.SetActive(false);
            if (_blobkunaGo != null) _blobkunaGo.SetActive(false);
            if (_yujiDomainEnvGo != null) _yujiDomainEnvGo.SetActive(false);
            if (_megumiPuddleGo != null) _megumiPuddleGo.SetActive(false);
            if (_resonanceNailsGo != null) _resonanceNailsGo.SetActive(false);
            if (_jacobStonesGo != null) _jacobStonesGo.SetActive(false);
            if (_inumakiRecorderGo != null) _inumakiRecorderGo.SetActive(false);
            if (_yujoPurpleOrbGo != null) _yujoPurpleOrbGo.SetActive(false);
            for (int r = 0; r < _cursedRocks.Length; r++) if (_cursedRocks[r] != null) _cursedRocks[r].SetActive(false);
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int r = 0; r < _raccoonPool.Length; r++) if (_raccoonPool[r] != null) _raccoonPool[r].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            _engine.StartYutaYujiPreview();
            ResetRunTrackers(4, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMakiPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(5);
            PreparePreviewArena();
            _engine.StartMakiPreview();
            ResetRunTrackers(5, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterKusakabePreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(6);
            PreparePreviewArena();
            _engine.StartKusakabePreview();
            ResetRunTrackers(6, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMiguelLaruePreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(7);
            PreparePreviewArena();
            _engine.StartMiguelLaruePreview();
            ResetRunTrackers(7, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterAwakenedYujiPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(8);
            PreparePreviewArena();
            _engine.StartAwakenedYujiPreview();
            ResetRunTrackers(8, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterTodoYujiPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(9);
            PreparePreviewArena();
            _engine.StartTodoYujiPreview();
            ResetRunTrackers(9, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYujoPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(10);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujoPreview();
            ResetRunTrackers(10, false);
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
            if (_cam != null)
            {
                _camYaw = 0f; _camPitch = -0.10f;
                _cam.transform.position = new Vector3(_engine.sukunaX + 1.8f, 3.8f, _engine.sukunaZ + 9.2f);
                _cam.transform.LookAt(new Vector3(_engine.yujoX, 1.55f, _engine.yujoZ));
            }
        }

        public void EnterAngelPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(11);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartAngelPreview();
            ResetRunTrackers(11, false);
            ApplyShinjukuLighting(true, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYujiDomainPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(12);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujiDomainPreview();
            ResetRunTrackers(12, false);
            ApplyShinjukuLighting(true, false, false, false, true);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterNobaraCutscenePreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(12);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujiDomainPreview();
            for (int i = 0; i < 10; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            _engine.Update(0.016f, new ShinjukuInput { skipCutscene = true }, 0f);
            _engine.DamageYuji(ShinjukuEngine.R12_YUJI_MAX_HP * 0.80f, "捌");
            for (int i = 0; i < 24; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            ApplyShinjukuLighting(true, false, false, false, true);
            SetCursorLocked(false);
        }

        public void EnterMarvelPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(13);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelPreview();
            ResetRunTrackers(13, false);
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelBattlePreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(13);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            ResetRunTrackers(13, false);
            _engine.spideyZ = 6.2f;
            _engine.bossSukunaZ = -5.2f;
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelUltPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(13);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            _engine.spideyZ = 7.0f;
            _engine.bossSukunaZ = -5.5f;
            _engine.spideyHp = 800f;
            _engine.bossSukunaShrineActive = true;
            _engine.bossSukunaShrineT = 6.0f;
            _engine.TryCastMarvelUlt();
            for (int i = 0; i < 12; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            ProcessEvents();
            ApplyShinjukuLighting(true, false, false, false, false, true);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelFinisherPreview()
        {
            if (!IsActive) Enter();
            EnsureRoundAssets(13);
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            _engine.TriggerMarvelFinisherOutro();
            ProcessEvents();
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterCastShowcase(int group)
        {
            if (!IsActive) Enter();
            EnsureAllCastAssets();
            _showcaseMode = true;
            PreparePreviewArena();
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(false);
            if (_ui != null) _ui.SetActive(false);
            ApplyShinjukuLighting(true, false, false, false, false);
            if (_dirLight != null)
            {
                // Classic 3/4 anime key light angle so cel-shading side steps, folds & rim highlights pop clearly!
                _dirLight.transform.rotation = Quaternion.Euler(34f, 138f, 0f);
                _dirLight.color = new Color(1f, 0.97f, 0.94f);
                _dirLight.intensity = 1.10f;
            }
            if (_sukunaRig != null) _sukunaRig.root.SetActive(false);
            if (_heianRig != null) _heianRig.root.SetActive(false);

            if (group == 2)
            {
                if (_angelRig != null)
                {
                    _angelRig.root.SetActive(true);
                    _angelRig.root.transform.position = new Vector3(-2.4f, 0.25f, 0f);
                    _angelRig.root.transform.rotation = Quaternion.identity;
                    if (_angelRig.auraRing != null) _angelRig.auraRing.gameObject.SetActive(false);
                }
                if (_nobaraChamberGo != null)
                {
                    _nobaraChamberGo.SetActive(true);
                    _nobaraChamberGo.transform.position = new Vector3(0f, 0f, -0.1f);
                    Transform wall = _nobaraChamberGo.transform.Find("ChamberBackWall");
                    if (wall != null) wall.gameObject.SetActive(false);
                    Transform tbl = _nobaraChamberGo.transform.Find("ChamberTable");
                    if (tbl != null) tbl.gameObject.SetActive(false);
                    Transform rit = _nobaraChamberGo.transform.Find("RitualProp");
                    if (rit != null) rit.gameObject.SetActive(false);
                    Transform flr = _nobaraChamberGo.transform.Find("Cube");
                    if (flr != null) flr.gameObject.SetActive(false);
                    if (_nobaraChamberFlashGo != null) _nobaraChamberFlashGo.SetActive(false);
                    if (_nobaraChamberRig != null)
                    {
                        if (_nobaraChamberRig.armR != null) _nobaraChamberRig.armR.localEulerAngles = new Vector3(-28f, -18f, -16f);
                        if (_nobaraChamberRig.armL != null) _nobaraChamberRig.armL.localEulerAngles = new Vector3(-10f, 0f, 8f);
                    }
                }
                if (_blobkunaGo != null)
                {
                    _blobkunaGo.SetActive(true);
                    _blobkunaGo.transform.position = new Vector3(2.35f, 0f, 0.2f);
                    _blobkunaGo.transform.localScale = Vector3.one * 1.45f;
                }
                if (_cam != null)
                {
                    _cam.fieldOfView = 40f;
                    _cam.transform.position = new Vector3(0f, 1.48f, 6.2f);
                    _cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
                }
                return;
            }

            ShinjukuCharRig[] line = group == 0
                ? new ShinjukuCharRig[] { _sukunaRig, _gojoRig, _heianRig, _yujoRig, _kashimoRig }
                : new ShinjukuCharRig[] { _yujiRig, _higuRig, _yutaRig, _makiRig, _kusaRig, _miguelRig, _larueRig, _chosoRig, _todoRig };

            float spacing = group == 0 ? 2.15f : 1.75f;
            float startX = -spacing * (line.Length - 1) * 0.5f;
            for (int i = 0; i < line.Length; i++)
            {
                ShinjukuCharRig r = line[i];
                if (r == null) continue;
                r.root.SetActive(true);
                r.root.transform.position = new Vector3(startX + i * spacing, 0f, 0f);
                r.root.transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Front faces Unity +Z toward camera!
                if (r.infinitySphere != null) r.infinitySphere.gameObject.SetActive(false);
                if (r.auraRing != null) r.auraRing.gameObject.SetActive(false);
                if (r.body != null) { r.body.localEulerAngles = Vector3.zero; r.body.localPosition = Vector3.zero; }
                // Unity LH coords for -Y hanging limbs: armL outward = -Z, armR outward = +Z!
                if (r.armL != null) r.armL.localEulerAngles = new Vector3(-6f, 0f, -12f);
                if (r.armR != null) r.armR.localEulerAngles = new Vector3(-16f, 0f, 13f);
                if (r.armL2 != null) r.armL2.localEulerAngles = new Vector3(-10f, 0f, -18f);
                if (r.armR2 != null) r.armR2.localEulerAngles = new Vector3(-10f, 0f, 18f);
                if (r.forearmL != null) r.forearmL.localEulerAngles = new Vector3(-22f, 0f, 4f);
                if (r.forearmR != null) r.forearmR.localEulerAngles = new Vector3(-28f, 0f, -4f);
                if (r.forearmL2 != null) r.forearmL2.localEulerAngles = new Vector3(-26f, 0f, 5f);
                if (r.forearmR2 != null) r.forearmR2.localEulerAngles = new Vector3(-26f, 0f, -5f);
                if (r.legL != null) r.legL.localEulerAngles = new Vector3(-4f, 0f, -4f);
                if (r.legR != null) r.legR.localEulerAngles = new Vector3(5f, 0f, 4f);
                if (r.shinL != null) r.shinL.localEulerAngles = new Vector3(8f, 0f, 0f);
                if (r.shinR != null) r.shinR.localEulerAngles = new Vector3(8f, 0f, 0f);
            }
            if (_cam != null)
            {
                _cam.fieldOfView = group == 0 ? 38f : 44f;
                float camZ = group == 0 ? 10.6f : 12.2f;
                _cam.transform.position = new Vector3(0f, 1.50f, camZ);
                _cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
            }
        }

        private void PreparePreviewArena()
        {
            _paused = false; _isFps = false; _camYaw = 0f; _camPitch = -0.10f; _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f; _jacobStrikeFlashT = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_yujiRig != null) _yujiRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_xSlashGo != null) _xSlashGo.SetActive(false);
            if (_miguelRig != null) _miguelRig.root.SetActive(false);
            if (_larueRig != null) _larueRig.root.SetActive(false);
            if (_chosoRig != null) _chosoRig.root.SetActive(false);
            if (_larueHandGo != null) _larueHandGo.SetActive(false);
            if (_scissorLineGo != null) _scissorLineGo.SetActive(false);
            if (_supernovaGo != null) _supernovaGo.SetActive(false);
            if (_fugaPillarGo != null) _fugaPillarGo.SetActive(false);
            if (_bloodDomeGo != null) _bloodDomeGo.SetActive(false);
            if (_todoRig != null) _todoRig.root.SetActive(false);
            if (_yujoRig != null) _yujoRig.root.SetActive(false);
            if (_boogieRingGo != null) _boogieRingGo.SetActive(false);
            if (_yujoDomainDomeGo != null) _yujoDomainDomeGo.SetActive(false);
            if (_angelRig != null) _angelRig.root.SetActive(false);
            if (_nobaraChamberGo != null) _nobaraChamberGo.SetActive(false);
            if (_blobkunaGo != null) _blobkunaGo.SetActive(false);
            if (_yujiDomainEnvGo != null) _yujiDomainEnvGo.SetActive(false);
            if (_megumiPuddleGo != null) _megumiPuddleGo.SetActive(false);
            if (_resonanceNailsGo != null) _resonanceNailsGo.SetActive(false);
            if (_jacobStonesGo != null) _jacobStonesGo.SetActive(false);
            if (_inumakiRecorderGo != null) _inumakiRecorderGo.SetActive(false);
            if (_yujoPurpleOrbGo != null) _yujoPurpleOrbGo.SetActive(false);
            for (int r = 0; r < _cursedRocks.Length; r++) if (_cursedRocks[r] != null) _cursedRocks[r].SetActive(false);
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int r = 0; r < _raccoonPool.Length; r++) if (_raccoonPool[r] != null) _raccoonPool[r].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
        }

        public void EnterKashimoPreview()
        {
            if (!IsActive) Enter();
            PreviewKashimoGauntlet();
        }

        private void PreviewKashimoGauntlet()
        {
            if (!IsActive || _engine == null) return;
            EnsureRoundAssets(2);
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_heianRig != null) _heianRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(true);
            _engine.StartKashimoGauntletPreview();
            ResetRunTrackers(2, false);
            ApplyShinjukuLighting(true, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

    }
}
