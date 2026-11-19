/*
 * Plugin.cs
 *  
 * Initializes the mod and applies all patches on load
 */

using BepInEx;
using HarmonyLib;
using LocalRepoWiki.Custom;
using LocalRepoWiki.Utilities;
using UnityEngine;

namespace LocalRepoWiki
{
    [BepInPlugin("com.octeam.localrepowiki", "Local REPO Wiki", "0.0.0")]
    public class Plugin : BaseUnityPlugin
    {

        public static Plugin instance;
        private Harmony harmony; // Harmony instance to patch with

        /*
         * Load all patches when the plugin wakes up
         */
        private void Awake()
        {
            instance = this;

            if (Application.isEditor)
            {
                return;
            }

            // instantiate Harmony
            harmony = new Harmony("com.octeam.localrepowiki");

            instance.Logger.LogInfo("Setting up configuration. . .");
            ConfigHelper.Initialize(Config);

            // announce success and next step
            LogInfo("Loaded successfully! Loading patches. . .");

            
            // apply all patches
            harmony.PatchAll();
            LogInfo("Patches loaded");

            // load the assets from bundles
            AssetHelper.LoadBundles();

            StartCoroutine(UiManager.Initialize());

            Plugin.LogInfo("Newest 2");
        }

        public static void LogInfo(string msg)
        {
            if (!Application.isEditor && ConfigHelper.EnableDebug())
                instance.Logger.LogInfo($"Local REPO Wiki: {msg}");
        }

        public static void LogError(string msg)
        {
            if (!Application.isEditor && ConfigHelper.EnableDebug())
                instance.Logger.LogError($"Local REPO Wiki: {msg}");
        }
    }
}
