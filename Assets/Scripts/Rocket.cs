using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GridBrushBase;

public class Rocket : MonoBehaviour
{
    [SerializeField] Transform arrow;
    [SerializeField] Transform DemiCircle;
    private const float CurrnetRocketAngleRotation=0;
    private float MaxRocketXTransition ;
    private float RocketXPosition;
    private float RocketAngle;
    private float ArrowScale;
    [SerializeField]private float JumpForce = 20f;
    private bool OppositeForceAdded;
    [SerializeField]private bool IsOnTheBase;
    private Rigidbody2D RocketRb;

    private GameState gameState;

    public event EventHandler OnRocketJumped;
    public event EventHandler GameOverEvent;
    private enum GameState
    {
        Playing,
        GameOver
    }

    Arrow arrowScript;

    private static Rocket instance;
    public static Rocket GetInstance()
    { return instance; }


    private void Awake()
    {
        instance = this;

        gameState = GameState.Playing;
        ArrowScale = 0;
        RocketAngle = 0f;
        MaxRocketXTransition = 5f;
        OppositeForceAdded = false;
        IsOnTheBase = true;
        arrowScript = new Arrow(arrow);
        RocketRb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (gameState == GameState.Playing)
        {
            if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && IsOnTheBase)
            {
                arrowScript.RotateArrow();
                Show(DemiCircle);
                Show(arrow);
            }

            if ((Input.GetKeyUp(KeyCode.Space) || Input.GetMouseButtonUp(0)) && IsOnTheBase)
            {
                IsOnTheBase = false;
                OppositeForceAdded = false;
                ArrowScale = GetArrowScaleX();
                Hide(DemiCircle);
                Hide(arrow);
                RocketAngle = arrowScript.getArrowAngle() - 270;
                ControleRochMovement(RocketAngle);
                RocketXPosition = GetRocketXposition();
                if (OnRocketJumped != null)
                {
                    OnRocketJumped(this, EventArgs.Empty);
                }

            }
            if (RocketAngle != CurrnetRocketAngleRotation)
            {
                FixRockRotation();
            }
            if (!OppositeForceAdded)
            {
                OppositeForceAdded = true;
                FixRocketXPosition();

            }

        }
        else
        {
            RocketRb.bodyType = RigidbodyType2D.Static;
            Hide(DemiCircle);
            Hide(arrow);
        }






    }

    private void FixRocketXPosition()
    {
        float OppositeForce= JumpForce * .6f;
        if (GetRocketXposition() > MaxRocketXTransition + RocketXPosition)
        {
            RocketRb.AddForce(transform.right * -OppositeForce);
        }
        else if (GetRocketXposition() < RocketXPosition - MaxRocketXTransition)
        {
            RocketRb.AddForce(transform.right * OppositeForce);
        }
    }
    private void ControleRochMovement(float MoveAngel)
    {
        gameObject.transform.rotation = Quaternion.Euler(0, 0, MoveAngel);
        if(ArrowScale < 0.5f)
        {
            ArrowScale = 0.5f;
        }
        if (MoveAngel < -30 && MoveAngel > 30)
        {
            ArrowScale = 0.3f;
        }

        
        RocketRb.AddForce(transform.up * JumpForce * ArrowScale, ForceMode2D.Impulse);




    }
    private void Show(Transform Object)
    {
        float ScaleSpeed = 4f;
        if (Object.localScale.x<1 && Object.localScale.y < 1&& Object.localScale.z < 1)
        {
            Object.localScale += new Vector3(0.1f, 0.1f, 0.1f)*Time.deltaTime*ScaleSpeed;
        }
    }
    private float GetArrowScaleX()
    {
        return arrow.localScale.x;
    }
    private void FixRockRotation()
    {

        float RoatationSpeed = 20f;
        float Direction;
        if(RocketAngle > CurrnetRocketAngleRotation)
        {
            Direction = -1f;
        }
        else
        {
            Direction = 1f;
        }
        RocketAngle += Direction * RoatationSpeed * Time.deltaTime;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, RocketAngle);

    }
    private float GetRocketXposition()
    {
        return gameObject.transform.position.x;
    }
    private void Hide(Transform Object)
    {
        Object.localScale = new Vector3(0, 0, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Base"))
        {
            IsOnTheBase = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Meteor"))
        {
            if (GameOverEvent != null)
            {
                GameOverEvent(this, EventArgs.Empty);
            }
            gameState = GameState.GameOver;
        }
    }
    public class Arrow
    {
        private Transform arrowTransform;
        private float AngleLimitArrowRotation = 50f;
        private float ArrowAngle = 270f;
        private float rotationSpeed = 55f;
        private float currentAngle = 270f;
        private int rotationDirection = 1;

        public Arrow(Transform arrowTransform)
        {
            this.arrowTransform = arrowTransform;
        }

        public void RotateArrow()
        {
            currentAngle += rotationSpeed * rotationDirection * Time.deltaTime;

            float minAngle = ArrowAngle - AngleLimitArrowRotation;
            float maxAngle = ArrowAngle + AngleLimitArrowRotation;

            if (currentAngle > maxAngle)
            {
                currentAngle = maxAngle;
                rotationDirection *= -1;
            }
            else if (currentAngle < minAngle)
            {
                currentAngle = minAngle;
                rotationDirection *= -1;
            }

            arrowTransform.rotation = Quaternion.Euler(0, 0, currentAngle);
        }


        public float getArrowAngle()
        {
            return arrowTransform.eulerAngles.z;
        }
    }
}
