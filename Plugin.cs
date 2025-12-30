using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using System.Collections.Generic;
using System;
using BepInEx.Logging;

namespace AviassemblyHomepageMod
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "me.almana.aviassembly.homepagemod";
        public const string PLUGIN_NAME = "Planes Folder Button";
        public const string PLUGIN_VERSION = "1.0.0";

        private GameObject _folderBtnObj;
        private float _checkTimer = 0f;
        public static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
        }

        private void Update()
        {
            if (_folderBtnObj != null) return;

            _checkTimer += Time.deltaTime;
            if (_checkTimer < 1f) return;
            _checkTimer = 0f;

            TryCreateButton();
        }

        private void TryCreateButton()
        {
            Button[] buttons = FindObjectsOfType<Button>(true);
            Button saveBtn = buttons.FirstOrDefault(b => b.name == "SavePlane");

            if (saveBtn == null) return;

            Logger.LogInfo($"{PLUGIN_NAME}: Found 'SavePlane'. Cloning...");

            _folderBtnObj = Instantiate(saveBtn.gameObject);
            _folderBtnObj.transform.SetParent(saveBtn.transform.parent, false);
            _folderBtnObj.name = "Open Plane Designs";


            Button btnComp = _folderBtnObj.GetComponent<Button>();
            btnComp.onClick = new Button.ButtonClickedEvent();
            btnComp.onClick.AddListener(OpenFolder);

            // Visuals
            Image bgImage = _folderBtnObj.GetComponent<Image>();
            Image iconImage = null;
            var images = _folderBtnObj.GetComponentsInChildren<Image>(true);
            foreach (var img in images) { if (img != bgImage) { iconImage = img; break; } }

            Sprite folderSprite = Resources.FindObjectsOfTypeAll<Sprite>().FirstOrDefault(s => s.name.IndexOf("Folder", System.StringComparison.OrdinalIgnoreCase) >= 0);
            if (folderSprite == null) folderSprite = Resources.FindObjectsOfTypeAll<Sprite>().FirstOrDefault(s => s.name.IndexOf("Dir", System.StringComparison.OrdinalIgnoreCase) >= 0);
            if (folderSprite == null) folderSprite = Resources.FindObjectsOfTypeAll<Sprite>().FirstOrDefault(s => s.name.IndexOf("Import", System.StringComparison.OrdinalIgnoreCase) >= 0);

            if (folderSprite != null)
            {
                if (iconImage != null) iconImage.sprite = folderSprite;
                else if (bgImage != null) bgImage.sprite = folderSprite;
            }

            var tmp = _folderBtnObj.GetComponentInChildren<TextMeshProUGUI>(true);
            var txt = _folderBtnObj.GetComponentInChildren<Text>(true);

            if (tmp != null)
            {
                tmp.text = "Open Plane Designs";
                tmp.gameObject.SetActive(true);
            }
            else if (txt != null)
            {
                txt.text = "Open Plane Designs";
                txt.gameObject.SetActive(true);
            }

            RectTransform saveRect = saveBtn.GetComponent<RectTransform>();
            LayoutGroup layout = saveBtn.transform.parent.GetComponent<LayoutGroup>();

            Logger.LogInfo($"[Position Debug] Save Btn Pos: {saveRect.position}");

            if (layout != null)
            {
                _folderBtnObj.transform.SetAsLastSibling();
                LayoutRebuilder.ForceRebuildLayoutImmediate(saveBtn.transform.parent as RectTransform);
            }
            else
            {
                Vector3 startPos = saveRect.position;
                Vector3 direction = saveRect.right;
                Vector3 targetPos = startPos + (direction * 57.25f);

                _folderBtnObj.transform.position = targetPos;
                _folderBtnObj.transform.rotation = saveRect.rotation;
                _folderBtnObj.transform.localScale = saveRect.localScale;
            }
        }

        private static void OpenFolder()
        {
            string path = System.IO.Path.Combine(Application.persistentDataPath, "Plane Designs");
            if (!System.IO.Directory.Exists(path)) System.IO.Directory.CreateDirectory(path);
            Application.OpenURL("file://" + path);
        }
    }
}
