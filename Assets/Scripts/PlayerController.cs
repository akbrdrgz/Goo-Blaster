using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float leftBoundPadding;
    [SerializeField] float rightBoundPadding;
    [SerializeField] float upBoundPadding;
    [SerializeField] float downBoundPadding;
    [SerializeField] Animator animator;

    Shooter playerShooter; // NEW
    InputAction moveAction;
    InputAction fireAction; // NEW

    Vector2 moveVector;
    Vector2 minBounds;
    Vector2 maxBounds;

    public GameObject GameManager; //reference to game managegr

    public void Init()
    {
        gameObject.SetActive(true);
    }

    void Start()
    {
        playerShooter = GetComponent<Shooter>(); // NEW

        moveAction = InputSystem.actions.FindAction("Move");
        fireAction = InputSystem.actions.FindAction("Fire"); // NEW

        InitBounds();
    }

    void Update()
    {
        MovePlayer();
        FireShooter(); // NEW
    }

    void InitBounds()
    {
        Camera mainCamera = Camera.main;
        minBounds = mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
    }

    void MovePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        Vector3 newPos = transform.position + new Vector3(moveVector.x, moveVector.y, 0f) * moveSpeed * Time.deltaTime;

        newPos.x = Math.Clamp(newPos.x, minBounds.x + leftBoundPadding, maxBounds.x - rightBoundPadding);
        newPos.y = Math.Clamp(newPos.y, minBounds.y + downBoundPadding, maxBounds.y - upBoundPadding);

        transform.position = newPos;

        if(moveVector != Vector2.zero)
        {
            animator.SetBool("isMoving", true);
        } else
        {
            animator.SetBool("isMoving", false);
        }
    }

    // ---- NEW - START ----
    void FireShooter()
    {
        playerShooter.isFiring = fireAction.IsPressed();
    }
}
