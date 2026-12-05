using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ItemPickup : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemData item;
    public int amount = 1;
    public bool isBoneHealthPickup = false; // Check this box on your Bone prefab!

    [Header("Floating Animation")]
    public float floatAmplitude = 0.15f;
    public float floatFrequency = 3f;
    public float pickupDelay = 0.3f;

    private Vector3 startPos;
    private float spawnTime;

    void Start()
    {
        startPos = transform.position;
        spawnTime = Time.time;
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin((Time.time - spawnTime) * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    void OnTriggerEnter2D(Collider2D other) => TryCollect(other);
    void OnTriggerStay2D(Collider2D other) => TryCollect(other);

    private void TryCollect(Collider2D other)
    {
        if (Time.time - spawnTime < pickupDelay) return;

        // 1. Handle Bone Pickups (Adds 3 charges, up to 6 bones / 18 HP max)
        if (isBoneHealthPickup)
        {
            if (other.TryGetComponent(out Health health) && !health.IsFullHealth())
            {
                health.Heal(3); // 1 Bone = 3 charges
                Destroy(gameObject);
            }
            return;
        }

        // 2. Handle Keys & Gems
        if (other.TryGetComponent(out Inventory inventory))
        {
            inventory.AddItem(item, amount);
            Destroy(gameObject);
        }
    }
}