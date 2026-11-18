/*
 * ConfigHelper.cs
 * 
 * Handles configuration implementation and fetching of values
 */

using BepInEx.Configuration;

namespace LocalRepoWiki.Utilities
{
    public class ConfigHelper
    {

        private static ConfigEntry<bool> enableDebug;
        public static bool EnableDebug() { return enableDebug == null || enableDebug.Value; }

        /*
         * Initialize all config values
         */
        public static void Initialize(ConfigFile config)
        {
            enableDebug = config.Bind("Debug", "EnableDebug", false, "Whether to spam the log with debug info");

        }

    }
}
