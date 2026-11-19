using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace LocalRepoWiki.Utilities
{
    public static class GameHelper
    {
        public static bool InLevel()
        {
            if (Application.isEditor)
                return false;
            return SemiFunc.RunIsArena() || SemiFunc.RunIsLevel() || SemiFunc.RunIsShop() || SemiFunc.RunIsRecording();
        }
    }
}
