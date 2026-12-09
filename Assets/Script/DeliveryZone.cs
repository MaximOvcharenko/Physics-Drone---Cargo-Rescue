using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerStay(Collider other)
    {
        Crate crate = other.GetComponentInParent<Crate>();
        if (crate == null) return;

        // Register the crate as delivered once it is released inside the target area
        if (!crate.isAttached && !crate.isDelivered)
        {
            crate.isDelivered = true;
            Debug.Log("Crate delivered: " + crate.name);

            if (gameManager != null)
            {
                gameManager.OnCrateDelivered();
            }
        }
    }
}
