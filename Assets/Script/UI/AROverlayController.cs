using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace IsyaRA.UI
{
    public class AROverlayController : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] public Button btnClose;
        [SerializeField] public TextMeshProUGUI txtStatus;
        [SerializeField] public TextMeshProUGUI txtAnimalDetected;

        private void OnEnable()
        {
            // Record AR Scan Progress when entering AR View
            if (ProgressManager.Instance != null)
            {
                ProgressManager.Instance.AddARScanned(1);
            }
        }

        public void SetDetectedAnimal(string animalName)
        {
            if (txtAnimalDetected != null) txtAnimalDetected.text = animalName;
            if (txtStatus != null) txtStatus.text = $"Terdeteksi: {animalName}";
        }
    }
}
