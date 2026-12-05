using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Player References")]
    public Health playerHealth;
    public Inventory playerInventory;

    [Header("Item Data Assets")]
    public ItemData keyItem;
    public ItemData gemItem;

    [Header("Bone UI (6 Slots, 3 Charges Each)")]
    public Image[] boneIcons;       // Drag all 6 BoneIcon UI Images here
    public Sprite bone3Charges;     // Full bone sprite (3 hits left)
    public Sprite bone2Charges;     // Cracked bone sprite (2 hits left)
    public Sprite bone1Charge;      // Heavily cracked bone sprite (1 hit left)

    [Header("Counter UI")]
    public TextMeshProUGUI keyCountText;
    public TextMeshProUGUI gemCountText;

    void Start()
    {
        if (playerHealth != null)
        {
            playerHealth.onHealthChanged.AddListener(UpdateBoneUI);
            UpdateBoneUI(playerHealth.currentHealth, playerHealth.maxHealth);
        }

        if (playerInventory != null)
        {
            playerInventory.onInventoryChanged.AddListener(UpdateInventoryUI);
            UpdateInventoryUI();
        }
    }

    public void UpdateBoneUI(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < boneIcons.Length; i++)
        {
            // Calculate how many charges (0 to 3) are in this specific bone slot
            int chargesInThisBone = Mathf.Clamp(currentHealth - (i * 3), 0, 3);

            if (chargesInThisBone == 0)
            {
                boneIcons[i].enabled = false; // Bone is broken/empty
            }
            else
            {
                boneIcons[i].enabled = true;

                if (chargesInThisBone == 3)
    boneIcons[i].sprite = bone3Charges;
else if (chargesInThisBone == 2)
    boneIcons[i].sprite = bone2Charges;
else if (chargesInThisBone == 1)
    boneIcons[i].sprite = bone1Charge;

boneIcons[i].SetNativeSize(); // Snaps the UI box to the sprite's true pixel size

            }
        }
    }

    public void UpdateInventoryUI()
    {
        keyCountText.text = playerInventory.GetItemCount(keyItem).ToString();
        gemCountText.text = playerInventory.GetItemCount(gemItem).ToString();
    }
}
