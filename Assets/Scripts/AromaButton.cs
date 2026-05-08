using UnityEngine;
using UnityEngine.UI;

public class AromaButton : MonoBehaviour
{
    public string aromaName;

    [Header("Görsel Ayarlar")]
    public Image buttonImage;
    public Color normalColor = Color.white;
    public Color selectedColor = Color.green;
    public Color lockedColor = Color.gray; // Kilitli buton rengi

    [Header("Iþýk Ayarý")]
    public GameObject selectionLight;

    AromaSelection aromaSelection;
    GameManager gameManager;

    bool isSelected = false;
    bool isUnlocked = false; // Kilidin açýk olup olmadýðýný tutar

    void Start()
    {
        aromaSelection = FindFirstObjectByType<AromaSelection>();
        gameManager = FindFirstObjectByType<GameManager>();

        CheckUnlockStatus(); // Baþlangýçta kilit durumunu kontrol et
    }

    // Kilidin açýk olup olmadýðýný kontrol eden fonksiyon
    public void CheckUnlockStatus()
    {
        if (gameManager != null && gameManager.unlockSystem != null)
        {
            // UnlockSystem içindeki listede bu aroma var mý bak
            isUnlocked = gameManager.unlockSystem.unlockedAromas.Contains(aromaName);
        }

        if (!isUnlocked)
        {
            if (buttonImage != null) buttonImage.color = lockedColor;
            if (selectionLight != null) selectionLight.SetActive(false);
        }
        else
        {
            if (buttonImage != null && !isSelected) buttonImage.color = normalColor;
        }
    }

    public void OnClick()
    {
        // 1. KONTROL: Kilitliyse hiçbir þey yapma
        if (!isUnlocked)
        {
            Debug.Log(aromaName + " henüz kilitli!");
            return;
        }

        // 2. KONTROL: Makine çalýþýyorsa seçime izin verme
        if (gameManager != null && !gameManager.CanSelect())
            return;

        isSelected = !isSelected;

        if (aromaSelection != null)
        {
            aromaSelection.ToggleAroma(aromaName);
        }

        UpdateVisual();
    }

    void UpdateVisual()
    {
        // Sadece kilit açýksa renk ve ýþýk deðiþebilir
        if (isUnlocked)
        {
            if (buttonImage != null)
                buttonImage.color = isSelected ? selectedColor : normalColor;

            if (selectionLight != null)
                selectionLight.SetActive(isSelected);
        }
    }

    public void ResetButton()
    {
        isSelected = false;
        CheckUnlockStatus(); // Reset atýldýðýnda kilidi tekrar kontrol et
    }
}