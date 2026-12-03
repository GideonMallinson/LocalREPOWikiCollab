/*
 * UiManager.cs
 * 
 * Manages UI state, opening, and current screen
 */

using BepInEx.Configuration;
using LocalRepoWiki.UI;
using LocalRepoWiki.Utilities;
using LocalREPOWikiDatabase.Utility;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LocalRepoWiki.Custom
{
    public class UiManager : MonoBehaviour
    {

        public static UiManager instance;

        private KeyboardShortcut closeShortcut = new KeyboardShortcut(KeyCode.Escape);
        private KeyboardShortcut openShortcut = new KeyboardShortcut(KeyCode.F3);

        [SerializeField] private GameObject mainPage;

        private WikiPage currentPage;
        private GameObject canvas;

        private void Awake()
        {

            Plugin.LogInfo("Initializing database");
            DatabaseHelper.Initialize();

            if (!Application.isEditor)
                return;

            Plugin.LogInfo("Creating UiManager");

            instance = this;
            instance.canvas = this.gameObject;

            DontDestroyOnLoad(instance.gameObject);

            instance.currentPage = null;
        }

        /*
         * Initialize the UiManager and create the instance
         */
        public static IEnumerator Initialize()
        {
            yield return new WaitUntil(() => AssetHelper.loaded);

            Plugin.LogInfo("Creating UiManager");

            GameObject tempCanvas = Instantiate(AssetHelper.GetPrefab("MainCanvas"));
            instance = tempCanvas.GetComponent<UiManager>();
            instance.canvas = tempCanvas;

            instance.mainPage = AssetHelper.GetPrefab("MainPage");

            DontDestroyOnLoad(instance.gameObject);

            instance.currentPage = null;
        }

        /*
         * Handle opening and closing logic
         */
        private void LateUpdate()
        {
            if (!AssetHelper.loaded && !Application.isEditor)
                return;

            if (currentPage != null)
            {
                currentPage.enabled = true;
                HoldMenu();
            }

            if (openShortcut.IsDown())
            {
                if (currentPage == null)
                {
                    Open();
                }
                else
                {
                    GoBack();
                }
            } else if (closeShortcut.IsDown())
            {
                if (currentPage != null)
                {
                    GoBack();
                }
            }
        }

        /*
         * Open the main wiki page
         */
        private void Open()
        {
            if (GameHelper.InLevel())
                MenuManager.instance.PageCloseAll();

            Plugin.LogInfo("Opening menu!");
            SwitchPage(mainPage);
        }

        /*
         * Revert to the previous wiki page
         */
        public void GoBack()
        {
            Plugin.LogInfo("Going back!");
            WikiPage previousPage = currentPage.GoPrevious();
            DestroyImmediate(currentPage.gameObject);
            currentPage = previousPage;
        }

        private static void HoldMenu()
        {
            if (Application.isEditor)
                return;

            CursorManager.instance.Unlock(0.1f);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            InputManager.instance.DisableAiming(0.1f);
            InputManager.instance.DisableMovement(0.1f);
            InputManager.instance.DisableControlsSpecific(0.1f, new List<InputKey> { InputKey.Menu, InputKey.UIClick, InputKey.UINavigate, InputKey.UITabLeft, InputKey.UITabRight });
        }

        public static WikiPage SwitchPage(GameObject newPage)
        {
            Debug.Log("Switching page");

            if (instance == null)
                return null;

            if (instance.currentPage != null)
                instance.currentPage.enabled = false;

            instance.currentPage = Instantiate(newPage, instance.transform).GetComponent<WikiPage>();
            return instance.currentPage;
        }

        public static bool IsOpen()
        {
            return instance != null && instance.currentPage != null;
        }

    }
}
