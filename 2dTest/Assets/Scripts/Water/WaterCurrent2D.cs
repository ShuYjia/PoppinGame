using UnityEngine;

public class WaterCurrent2D : MonoBehaviour
{
    public string targetTag = "Player";
    public Vector2 direction = new Vector2(0, 1);
    public float strength = 5f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {

            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null)
            {
                rb.AddForce(direction.normalized * strength, ForceMode2D.Force);
            }
        }
    }
}
