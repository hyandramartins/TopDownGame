using System;
using System.Collections;
using UnityEditor.Callbacks;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    private Rigidbody2D rigidbodyPlayer;
    private Animator animatorPlayer;
    private Vector2 moveInput;
    private bool isKnockedBack;
    public PlayerCombat playerCombat;

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerCombat.Attack();
        }
    }
    void Start()
    {
        rigidbodyPlayer = GetComponent<Rigidbody2D>();
        animatorPlayer = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (isKnockedBack == false)
        {
            if (PauseController.IsGamePaused)
            {
                if (rigidbodyPlayer.linearVelocity != Vector2.zero)
                {
                    rigidbodyPlayer.linearVelocity = Vector2.zero;
                    StopMovementAnimations();
                }
                return;
            }
            //Debug.Log("Velocidade: " + rigidbodyPlayer.linearVelocity);
            //Debug.Log("Input: " + moveInput);
            rigidbodyPlayer.linearVelocity = StatsPlayer.Instance.speed * moveInput;
            animatorPlayer.SetBool("isWalking", rigidbodyPlayer.linearVelocity.magnitude > 0);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        //animatorPlayer.SetBool("isWalking", true);

        if (context.canceled)
        {
            StopMovementAnimations();
        }

        moveInput = context.ReadValue<Vector2>();
        //Debug.Log(moveInput);
        animatorPlayer.SetFloat("InputX", moveInput.x);
        animatorPlayer.SetFloat("InputY", moveInput.y);
        //moveInput = context.ReadValue<Vector2>().normalized; 
    }

    void StopMovementAnimations()
    {
        animatorPlayer.SetBool("isWalking", false);
        animatorPlayer.SetFloat("LastInputX", moveInput.x);
        animatorPlayer.SetFloat("LastInputY", moveInput.y);
    }

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        isKnockedBack = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rigidbodyPlayer.linearVelocity = direction * force;
        StartCoroutine(KnockbackCounter(stunTime));
    }

    IEnumerator KnockbackCounter(float time)
    {
        yield return new WaitForSeconds(time);
        rigidbodyPlayer.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }
}
