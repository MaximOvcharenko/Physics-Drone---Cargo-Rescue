using UnityEngine;

public class PropellerSpinner : MonoBehaviour
{
    public Transform[] propellers;
    public float rotationSpeed = 1200f; // Degrees per second
    public Vector3 rotationAxis = Vector3.up;

    void Update()
    {
        // If no array is assigned, spin this object itself
        if (propellers == null || propellers.Length == 0)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);
            return;
        }

        for (int i = 0; i < propellers.Length; i++)
        {
            if (propellers[i] != null)
            {
                propellers[i].Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);
            }
        }
    }
}
