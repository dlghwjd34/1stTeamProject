using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Guppy
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        public GameObject textUI;                       //Text컨테이너 오브젝트 연결
        public TextMeshProUGUI interactionText;         //Text 연결

        void Awake()
        {
            Instance = this;
        }

        public void ShowText(string message)
        {
            interactionText.text = message;
            textUI.SetActive(true);
        }

        public void HideText()
        {
            textUI.SetActive(false);
        }
    }
}