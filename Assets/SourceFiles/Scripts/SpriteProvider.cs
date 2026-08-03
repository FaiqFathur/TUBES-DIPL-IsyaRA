using UnityEngine;

/// <summary>
/// Helper untuk kasih sprite hewan/apel ke IsyaUIBuilder.
/// Drag sprite dari Project ke slot di Inspector object IsyaUIBuilder.
/// </summary>
[System.Serializable]
public class SpriteProvider : MonoBehaviour
{
    public static SpriteProvider Instance { get; private set; }

    [Header("Drag sprite hewan & buah dari Project ke sini")]
    public Sprite iconKucing;
    public Sprite iconAnjing;
    public Sprite iconAyam;
    public Sprite iconRusa;
    public Sprite iconHarimau;
    public Sprite iconKuda;
    public Sprite iconApel;
    public Sprite iconBintang;
    public Sprite iconHome;
    public Sprite iconProfile;

    void Awake()
    {
        Instance = this;
    }

    public Sprite GetAnimalSprite(string animalName)
    {
        switch (animalName.ToLower())
        {
            case "kucing": return iconKucing;
            case "anjing": return iconAnjing;
            case "ayam":   return iconAyam;
            case "rusa":   return iconRusa;
            case "harimau":return iconHarimau;
            case "kuda":   return iconKuda;
            default:       return null;
        }
    }

    public Sprite GetFruitSprite()
    {
        return iconApel;
    }

    public Sprite GetStarSprite()
    {
        return iconBintang;
    }
}
