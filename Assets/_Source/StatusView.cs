using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Source
{
    public class StatusView : MonoBehaviour
    {
        public TextMeshProUGUI hpText;
        public TextMeshProUGUI manaText;
        public TextMeshProUGUI coinsText;
        public TextMeshProUGUI medkitText;
        
        public Button healButton;
        public Button spellButton;
        
        public GameObject warningPannel;
        public GameObject gameOverPannel;
        
        public Color normalColor = Color.white;
        public Color warningColor = Color.red;
    }
}