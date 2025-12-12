using UnityEngine;
using TMPro;

namespace Test
{
    public class InteractiveUI : MonoBehaviour
    {

        #region Variables
        public GameObject comment;
        public TextMeshProUGUI commentText;
        #endregion

        #region Custom Method
        public void ShowComment(string action)
        {
            commentText.text = action;
        }
        public void HideActionUI()
        {
            commentText.text = "";
        }  

        #endregion
    }
}
