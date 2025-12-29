using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine. InputSystem; //Uden at bruge denne kan vi ikke få fat i vores Input system

public class playerMovement : MonoBehaviour
{
    private Vector2 movement; //Vi laver en vector2 der kan holde på vores input fra WASD
    private Rigidbody2D myBody; //Vi laver en rigidbody2D variable så vi kan pille ved den i koden
    private Animator myAnimator; //En Animator variable så vi kan pille ved animationer i koden

    [SerializeField] private int speed = 5; //Hastigheden vi bevæger os med

    private void Awake() //Awake er den første funktion der kører når scriptet bliver aktiveret
    {
        myBody = GetComponent<Rigidbody2D>(); //Vi skal bruge den rigidbody2D der sidder på vores gameobject
        myAnimator = GetComponent<Animator>(); //Vi skal også bruge den Animator der sidder på vores gameobject
    }

    private void OnMovement(InputValue value) //Her leder vi efter input fra vores Input Action
    {
        movement = value.Get<Vector2>(); //Movement vector2en sætter vi til at være den vector2 vi får fra vores Input Action

        if (movement.x != 0 || movement.y != 0)
        {
            myAnimator.SetFloat("x", movement.x);
            myAnimator.SetFloat("y", movement.y);

            myAnimator.SetBool("isWalking", true); //Hvis vi bevæger os sætter vi isWalking til true, ellers false
        }
        else
        {
            myAnimator.SetBool("isWalking", false);
        }
    }

    private void FixedUpdate() //FixedUpdate er god til fysik opdateringer
    {
        myBody.linearVelocity = movement * speed; //Her sætter vi hastigheden til at være vores input gange med hastigheden
    }
}