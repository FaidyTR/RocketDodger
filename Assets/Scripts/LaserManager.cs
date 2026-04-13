using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using static LaserManager;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class LaserManager : MonoBehaviour
{
    private const float LazerWidth = 1.8f;
    private const float LaserSpawnSpeed = 100f;
    [SerializeField]private const float LaserDespawnSpeed = 100f;
    private KeyCode pressedKey;
    private bool IsLaserActive;
    public GameObject Rocket;

    private static LaserManager instance;
    public static LaserManager GetInstance()
    {
        return instance;
    }
    public bool GetIsLaserActive()
    {
        return IsLaserActive;
    }
    public float GetLaserDamage(string lasername)
    {
        switch (lasername)
        {
            case "laserRed":
                return 20f;
            case "laserGreen":
                return 8f;
            case "laserBlue":
                return 2f;
            case "shield":
                return 40f;
            default:
                return 0f;
        }
    }

    [SerializeField] private laser[] Powers;
    public enum Power
    {
        Red,
        Green,
        Blue,
        sheild,
    }
    private void Awake()
    {
        instance = this;

        for (int i = 0; i < Powers.Length; i++)
        {
            laser laser = Powers[i];
            laser.SetLazerData(laser.powerType);
            laser.InitializeLaser();
        }
    }
    private void Update()
    {
        ControleLazerPosition();
        for (int i = 0; i < Powers.Length; i++)
        {
            laser power = Powers[i];
            if (Input.GetKey(power.keycode) && (AllTheLasersAreInactive() || power.keycode==pressedKey))
            {
                pressedKey = power.keycode;
                power.LaserSpawn();
                power.BoxColliderHandler();
                power.SetIsLaserActive(true);
                IsLaserActive = true;

            }
            else if (Input.GetKeyUp(power.keycode) && power.GetIsLaserActive())
            {
                power.LaserDespawn();
                power.BoxColliderHandler();
                power.SetIsLaserActive(false);
                IsLaserActive = false;
            }
        }

    }
    private void ControleLazerPosition()
    {
        gameObject.transform.position = Rocket.transform.position;
        gameObject.transform.rotation = Rocket.transform.rotation;
    }
    private bool AllTheLasersAreInactive()
    {
        for (int i = 0; i < Powers.Length; i++)
        {
            if (Powers[i].GetIsLaserActive())
            {
                return false;
            }
        }
        return true;
    }

    [Serializable]
    class laser
    {
        [SerializeField] public Power powerType;
        [SerializeField] private Transform powerGameObject;
        private float Damage;
        private float MaxHeight;
        private float height;
        private bool IsLaserActive;
        public KeyCode keycode;
        private BoxCollider2D LaserBoxCollider;
        private SpriteRenderer PowerSpriteRenderer;
        private CircleCollider2D ShieldCircleCollider;

        public void InitializeLaser()
        {
            height = 0f;
            IsLaserActive = false;
            PowerSpriteRenderer = powerGameObject.GetComponent<SpriteRenderer>();
            PowerSpriteRenderer.size = new Vector2(LazerWidth, height);
            if (powerType == Power.sheild)
            {
                ShieldCircleCollider = powerGameObject.GetComponent<CircleCollider2D>();
                LaserBoxCollider = null;
                ShieldCircleCollider.radius = height;
            }
            else
            {
                LaserBoxCollider = powerGameObject.GetComponent<BoxCollider2D>();
                ShieldCircleCollider = null;
                LaserBoxCollider.size = new Vector2(LazerWidth, height);
            }
        }
        public void SetLazerData(Power laserType)
        {
            switch (laserType)
            {
                case Power.Red:
                    keycode = KeyCode.Q;
                    Damage = 15f;
                    MaxHeight = 15f;
                    IsLaserActive = false;
                    break;
                case Power.Green:
                    keycode = KeyCode.W;
                    Damage = 5f;
                    MaxHeight = 40f;
                    IsLaserActive = false;
                    break;
                case Power.Blue:
                    keycode = KeyCode.E;
                    Damage = 0;
                    MaxHeight = 20;
                    IsLaserActive = false;
                    break;
                case Power.sheild:
                    keycode = KeyCode.R;
                    Damage = 1f;
                    MaxHeight = 2f                              ;
                    IsLaserActive = false;
                    break;

            }
        }
        public void LaserSpawn()
        {
            if (height <= MaxHeight)
            {
                height += LaserSpawnSpeed * Time.deltaTime;

            }
            if(height > MaxHeight)
            {
                height = MaxHeight;
            }
            PowerSpriteRenderer.size = new Vector2(LazerWidth, height);
        }
        public void LaserDespawn()
        {
            height = 0;
            PowerSpriteRenderer.size = new Vector2(LazerWidth, height);

        }
        public void BoxColliderHandler()
        {
            if (powerType == Power.sheild)
            {
                ShieldCircleCollider.radius = height * .5f;
                return;
            }
            LaserBoxCollider.size = new Vector2(LazerWidth, height);
            LaserBoxCollider.offset = new Vector2(0, height * .5f);
        }
        public bool GetIsLaserActive()
        {
            return IsLaserActive;
        }
        public void SetIsLaserActive(bool isLaserActive)
        {
            IsLaserActive = isLaserActive;
        }


    }

}














