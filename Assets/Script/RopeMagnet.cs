using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RopeMagnet : MonoBehaviour
{
    [Header("Magnet Settings")]
    public float magnetRange = 3.5f;       // Distance at which crates start getting pulled (m)
    public float stickDistance = 1.2f;     // Distance at which crates stick to magnet/crate (m)
    public float pullAcceleration = 45f;   // Strength of magnetic pull
    public bool magnetOn = true;

    private Rigidbody magnetRb;
    private List<Crate> attachedCrates = new List<Crate>();
    private List<FixedJoint> activeJoints = new List<FixedJoint>();

    void Start()
    {
        magnetRb = GetComponent<Rigidbody>();
        magnetRb.solverIterations = 12;
    }

    void Update()
    {
        // Press Space to switch the magnet OFF / ON
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            magnetOn = !magnetOn;

            if (!magnetOn)
            {
                ReleaseAllCrates();
            }
        }
    }

    void FixedUpdate()
    {
        if (!magnetOn) return;

        for (int i = 0; i < Crate.allCrates.Count; i++)
        {
            Crate crate = Crate.allCrates[i];
            if (crate == null || crate.isAttached || crate.isDelivered) continue;

            // Find the closest point to stick to: either the magnet itself or an already-attached crate
            Rigidbody closestTarget = magnetRb;
            float closestDist = Vector3.Distance(crate.transform.position, magnetRb.position);

            for (int j = 0; j < attachedCrates.Count; j++)
            {
                Crate attached = attachedCrates[j];
                if (attached == null) continue;

                float d = Vector3.Distance(crate.transform.position, attached.transform.position);
                if (d < closestDist)
                {
                    closestDist = d;
                    closestTarget = attached.rb;
                }
            }

            if (closestDist <= stickDistance)
            {
                AttachCrate(crate, closestTarget);
            }
            else if (closestDist <= magnetRange)
            {
                // Apply a strong magnetic force pulling the crate towards the magnet
                Vector3 direction = (closestTarget.position - crate.transform.position).normalized;
                crate.rb.AddForce(direction * (pullAcceleration * crate.rb.mass));
            }
        }
    }

    void AttachCrate(Crate crate, Rigidbody targetBody)
    {
        FixedJoint joint = crate.gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = targetBody;
        joint.enableCollision = false;

        crate.isAttached = true;
        attachedCrates.Add(crate);
        activeJoints.Add(joint);
    }

    public void ReleaseAllCrates()
    {
        for (int i = 0; i < activeJoints.Count; i++)
        {
            if (activeJoints[i] != null)
            {
                Destroy(activeJoints[i]);
            }
        }
        activeJoints.Clear();

        for (int i = 0; i < attachedCrates.Count; i++)
        {
            if (attachedCrates[i] != null)
            {
                attachedCrates[i].isAttached = false;
            }
        }
        attachedCrates.Clear();
    }
}
