

using HarmonyLib;
using LocalRepoWiki.Custom;

namespace LocalRepoWiki.Patches
{
    [HarmonyPatch(typeof(MenuManager))]
    public class MenuManagerPatch
    {
        [HarmonyPatch("MenuEffectHover")]
        [HarmonyPrefix]
        public static bool MenuEffectHoverPatch()
        {
            if (UiManager.IsOpen())
                return false;

            return true;
        }
    }
}
