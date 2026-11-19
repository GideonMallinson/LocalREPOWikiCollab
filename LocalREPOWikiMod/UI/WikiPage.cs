/*
 * WikiPage.cs
 * 
 * base class for all screens on the wiki
 */

using LocalRepoWiki.Custom;
using UnityEngine;

namespace LocalRepoWiki.UI
{
    public class WikiPage : MonoBehaviour
    {
        public string pageName;

        private WikiPage previousPage;

        public WikiPage(WikiPage previousPage = null)
        {
            this.previousPage = previousPage;
        }

        public void SwitchPage(GameObject newPage)
        {
            Debug.Log("BUTTON PRESSED");
            SwitchPage(newPage, true);
        }

        public void SwitchPage(GameObject newPage, bool nested = true)
        {
            WikiPage page = UiManager.SwitchPage(newPage);

            if (page == null) return;

            if (nested) page.previousPage = this;
            else DestroyImmediate(this.gameObject);
        }

        public void GoBack()
        {
            UiManager.instance.GoBack();
        }

        internal WikiPage GoPrevious()
        {
            return previousPage;
        }

    }
}
