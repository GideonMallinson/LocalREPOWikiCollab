/*
 * Loads all assets from bundles at launch and serves them as necessary 
 */

using REPOLib;
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace LocalRepoWiki.Utilities
{
    public class AssetHelper
    {

        public static AssetBundle bundle;
        public static bool loaded = false;

        /*
         * Triggers the loading of all bundles from SkillFern.bundle
         */
        public static void LoadBundles() {
            Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "LocalREPOWikiMod.dll"));
            BundleLoader.LoadBundle(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "LocalREPOWiki.bundle"), OnBundleLoaded, loadContents: true);
        }

        /*
         * Triggers when bundles are loaded
         */
        static IEnumerator OnBundleLoaded(AssetBundle bundle) {
            Plugin.LogInfo("Assets successfully loaded!");

            AssetHelper.bundle = bundle;

            loaded = true;


            Plugin.LogInfo("All assets:");
            string[] strings = bundle.GetAllAssetNames();
            foreach (string s in strings)
                Plugin.LogInfo(s);
            
            yield break;
        }
        public static GameObject GetPrefab(string prefab) {
            return bundle.LoadAsset<GameObject>(prefab);
        }
    }
}
