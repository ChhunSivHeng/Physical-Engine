using UnityEngine;

public class SwordHit : MonoBehaviour
{
    public Collider swordCollider; // assign your sword collider here
    public float pushForce = 5f;   // how strong the push is

    private void Start()
    {
        if (swordCollider != null)
            swordCollider.enabled = false; // disable by default
    }

    // Called by animation events
    public void EnableDamage()
    {
        if (swordCollider != null)
            swordCollider.enabled = true;
    }

    public void DisableDamage()
    {
        if (swordCollider != null)
            swordCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!swordCollider.enabled)
            return;

        // Push objects with Rigidbody
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            Vector3 pushDir = other.transform.position - transform.position;
            pushDir.y = 0; // keep horizontal
            pushDir.Normalize();

            rb.AddForce(pushDir * pushForce, ForceMode.Impulse);
            Debug.Log("➡️ Pushed object: " + other.name);
        }
    }
}
