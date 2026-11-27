using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    Animator animator;
    Vector3 direction;
    [SerializeField]
    float speed;
    float maxSpeed;
    [SerializeField]
    private float runningMultiplier;
    bool running = false;
    int currentCollisionCount = 0;
    public bool onAir;
    private bool justJumped = false;

    private List<Rigidbody> ragdollRbs = new();
    private List<Collider> ragdollColliders = new();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        maxSpeed = speed * runningMultiplier;
        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
        {
            if (rb.gameObject == gameObject)
                continue;
            ragdollRbs.Add(rb);
            Collider collider = rb.GetComponent<Collider>();
            ragdollColliders.Add(collider);
            collider.enabled = false;
        }
        SetRagdoll(false);
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        direction = new Vector3(input.x, 0, input.y);
    }

    public void OnRun()
    {
        running = !running;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void SetAirbound(bool isAirbound)
    {
        animator.SetBool("OnAir", onAir);
    }

    private void SetRagdoll(bool ragdoll)
    {
        if (ragdoll)
        {
            animator.enabled = false;
            ragdollRbs.ForEach((rb) =>
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            });
            ragdollColliders.ForEach((collider) =>
            {
                collider.enabled = true;
            });
        }
        else
        {
            animator.enabled = true;
            ragdollRbs.ForEach((rb) =>
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            });
            ragdollColliders.ForEach((collider) =>
            {
                collider.enabled = false;
            });

        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        currentCollisionCount++;
        if (onAir)
        {
            SetAirbound(false);

        }
    }


    private void OnCollisionExit(Collision collision)
    {
        currentCollisionCount--;
        if (currentCollisionCount == 0)
        {
            SetAirbound(true);
            if (!justJumped)
                SetRagdoll(true);
        }

    }

    private void FixedUpdate()
    {
        var speedCurrent = rb.linearVelocity.magnitude;

        Debug.Log(rb.linearVelocity.magnitude / maxSpeed);
        animator.SetFloat("Speed", (speedCurrent < .1f)?0:rb.linearVelocity.magnitude / maxSpeed);
        rb.linearVelocity = direction * (!running ? speed : maxSpeed);
        if (direction != Vector3.zero)
            rb.MoveRotation(Quaternion.LookRotation(direction));
    }
}
