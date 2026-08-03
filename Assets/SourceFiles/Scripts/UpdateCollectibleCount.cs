using UnityEngine;
using TMPro;
using System; // Required for Type handling

public class UpdateCollectibleCount : MonoBehaviour
{
    private TextMeshProUGUI collectibleText; // Reference to the TextMeshProUGUI component

    void Start()
    {
        collectibleText = GetComponent<TextMeshProUGUI>();
        if (collectibleText == null)
        {
            Debug.LogError("UpdateCollectibleCount script requires a TextMeshProUGUI component on the same GameObject.");
            return;
        }
        UpdateCollectibleDisplay(); // Initial update on start
    }

    void Update()
    {
        UpdateCollectibleDisplay();
    }

    private void UpdateCollectibleDisplay()
    {
        int totalCollectibles = 0;

        // Hitung objek berbasi script Pickup yang ada di scene
#if UNITY_6000_0_OR_NEWER
        totalCollectibles = FindObjectsByType<Pickup>(FindObjectsSortMode.None).Length;
#else
        totalCollectibles = FindObjectsOfType<Pickup>().Length;
#endif

        // Update the collectible count display
        if (collectibleText != null)
        {
            collectibleText.text = $"Collectibles remaining: {totalCollectibles}";
        }
    }
}
