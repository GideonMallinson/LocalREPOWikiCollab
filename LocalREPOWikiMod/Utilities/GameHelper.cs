using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalRepoWiki.Utilities
{
    public static class GameHelper
    {
        public static bool InLevel()
        {
            return SemiFunc.RunIsArena() || SemiFunc.RunIsLevel() || SemiFunc.RunIsShop() || SemiFunc.RunIsRecording();
        }
    }
}
