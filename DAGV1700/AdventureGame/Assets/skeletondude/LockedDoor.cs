using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class LockedDoor : MonoBehaviour, IInteractable
{
    [Header("Lock Requirements")]
    public ItemData requiredItem;
    public int requiredAmount = 1;

    [Header("Unlock Event")]
    public UnityEvent onUnlock;             // Choose what happens in the Inspector!

    [Header("Visuals & Prompt")]
    public GameObject promptCanvas;         // Child World-Space Canvas for the prompt
    public Image itemIconUI;                // UI Image inside the prompt showing the key
    public TextMeshProUGUI promptTextUI;    // Text showing e.g. "[E] x1"

    private bool isUnlocked = false;

    void Start()
    {
        // Hide the prompt until the player walks close
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        // Automatically fill in the required item's icon and cost
        if (requiredItem != null && itemIconUI != null)
            itemIconUI.sprite = requiredItem.icon;

        if (promptTextUI != null)
            promptTextUI.text = $"[E] x{requiredAmount}";
    }

    // Show prompt when player enters the door's trigger zone
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isUnlocked) return;

        if (other.CompareTag("Player") && promptCanvas != null)
        {
            promptCanvas.SetActive(true);
        }
    }

    // Hide prompt when player walks away
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && promptCanvas != null)
        {
            promptCanvas.SetActive(false);
        }
    }

    // Called automatically by PlayerBrain when pressing 'E'
    public void Interact(GameObject interactor)
    {
        if (isUnlocked) return;

        if (interactor.TryGetComponent(out Inventory inventory))
        {
            if (inventory.HasItem(requiredItem, requiredAmount))
            {
                // Spend the item(s)
                inventory.RemoveItem(requiredItem, requiredAmount);
                Unlock();
            }
            else
            {
                Debug.Log($"Locked! Requires {requiredAmount}x {requiredItem.itemName}.");
            }
        }
    }

    private void Unlock()
    {
        isUnlocked = true;

        // Hide the lock prompt
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        // Fire whatever events you wired up in the Inspector!
        onUnlock?.Invoke();

        Debug.Log("Door unlocked!");
    }
}
