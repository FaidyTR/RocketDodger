using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static MeteorManager;
using TMPro;
using System;

public class Meteor : MonoBehaviour
{
    private float damadge;
    private float MeteorHealth;
    private float MeteorGravityScale;
    private string CollisionPowerName;
    private bool IsCollierWithPowr;
    private const float DestroyMeteorYPosition = -60f;
    private float DestroyMeteorScale;
    private float ByRocketForce;

    [SerializeField]private MeteorType meteorType;
    private Rigidbody2D MeteorRb;
    private CircleCollider2D MeteorCollider;
    List<DamadgePopUp> DamadgePopUps;
    private float DamadgePopUpXpositionEdge;
    private float DamadgePopUpYpositionEdge;

    private float timer;
    private float PopUpTime = .5f;
    private enum CollisionType
    {
        Rocket,
        RedLaser,
        GreenLaser,
        BlueLaser,
        Shield
    }
    private void SetMeteorData(MeteorType meteorType)
    {

        switch (meteorType)
        {
            case MeteorType.meteorBrownBig:
                MeteorHealth =100f;
                MeteorGravityScale = 0.03f;
                break;
            case MeteorType.meteorBrownMedium:
                MeteorHealth = 75f;
                MeteorGravityScale = 0.04f;
                break;
            case MeteorType.meteorBrownSmall:
                MeteorHealth = 50f;
                MeteorGravityScale = 0.05f;
                break;
            case MeteorType.meteorBrownVerySmall:
                MeteorHealth = 25f;
                MeteorGravityScale = 0.06f;
                break;
            case MeteorType.meteorGreyBig:
                MeteorHealth = 130f;
                MeteorGravityScale = 0.03f;
                break;
            case MeteorType.meteorGreyMedium:
                MeteorHealth = 90f;
                MeteorGravityScale = 0.04f;
                break;
            case MeteorType.meteorGreySmall:
                MeteorHealth = 70f;
                MeteorGravityScale = 0.05f;
                break;
            case MeteorType.meteorGreyVerySmall:
                MeteorHealth = 40f;
                MeteorGravityScale = 0.06f;
                break;
        }
    }
    private void SetDestroyAnimSize(MeteorType meteorType)
    {
        switch (meteorType)
        {
            case MeteorType.meteorBrownBig:
            case MeteorType.meteorGreyBig:
                DestroyMeteorScale = 1f;
                break;
            case MeteorType.meteorBrownMedium:
            case MeteorType.meteorGreyMedium:
                DestroyMeteorScale = .7f;
                break;
            case MeteorType.meteorBrownSmall:
            case MeteorType.meteorGreySmall:
                DestroyMeteorScale = .2f;
                break;
            case MeteorType.meteorBrownVerySmall:
            case MeteorType.meteorGreyVerySmall:
                DestroyMeteorScale = .1f;
                break;
        }
    }

    private void Awake()
    {
        DamadgePopUps = new List<DamadgePopUp>();
        MeteorRb = GetComponent<Rigidbody2D>();
        MeteorCollider = GetComponent<CircleCollider2D>();
        SetMeteorData(meteorType);
        MeteorRb.gravityScale = MeteorGravityScale;
        MeteorRb.bodyType= RigidbodyType2D.Dynamic;
        timer = .4f;
        IsCollierWithPowr = false;

    }
    private void Start()
    {
        Debug.Log("Metero health: " + MeteorHealth);
        Rocket.GetInstance().GameOverEvent += GameOver;
    }
    private void GameOver(object sender, EventArgs e)
    {
        if (MeteorRb != null)
        {
            MeteorRb.bodyType = RigidbodyType2D.Static;
        }

    }
    private void Update()
    {
        if (MeteorHealth <= 0 || transform.position.y< DestroyMeteorYPosition)
        {
            for (int i = 0; i < DamadgePopUps.Count; i++)
            {
                DamadgePopUp popup = DamadgePopUps[i];
                DamadgePopUps.RemoveAt(i);
                popup.DestroyText();
                i--;
            }
            HideMetero();
            SetDestroyAnimSize(meteorType);
            Transform DestroyMeteorAnim = Instantiate(GameAssets.GetInstance().DestroyMetorAnim);
            DestroyMeteorAnim.position = gameObject.transform.position;
            DestroyMeteorAnim.localScale = new Vector3(DestroyMeteorScale, DestroyMeteorScale, DestroyMeteorScale);
            Animator animator = DestroyMeteorAnim.GetComponent<Animator>();
            float clipLength = animator.GetCurrentAnimatorStateInfo(0).length;
            Destroy(DestroyMeteorAnim.gameObject, clipLength);
            Destroy(gameObject);
        }
        if (IsCollierWithPowr && LaserManager.GetInstance().GetIsLaserActive())
        {
            DamadgeHandler();
        }
        if (DamadgePopUps.Count > 0)
        {
            DamadgePopUpsHandler();
        }

        if (IsCollierWithPowr && !LaserManager.GetInstance().GetIsLaserActive())
        {
            IsCollierWithPowr = false;
            CollisionPowerName = null;
            //Debug.Log("Collision with power ended: " + meteorType);
        }
    }
    private void HideMetero()
    {
        gameObject.transform.localScale =  Vector3.zero ;
        MeteorCollider.enabled = false;
    }
    private void DamadgeHandler()
    {
        damadge = LaserManager.GetInstance().GetLaserDamage(CollisionPowerName);
        if (damadge >0)
        {
            if (timer <= 0)
            {
                damadge = UnityEngine.Random.Range(damadge - .5f * damadge, damadge + .5f * damadge);
                CreatDamadgePopUpText(damadge);
                MeteorHealth -= damadge ;
                timer = PopUpTime;
                //Debug.Log("damadge Deal :" + damadge + meteorType + "health is:" + MeteorHealth);

                if (CollisionPowerName == "laserBlue")
                {
                    Debug.Log("Blue laser hit meteor: " + meteorType);
                    MeteorRb.AddForce(new Vector2(0, 1) * 50, ForceMode2D.Force);
                }

            }
            else { timer-=Time.deltaTime; }

        }

        if (MeteorHealth < 0)
        {
            MeteorHealth = 0;
        }
    }

    private void CreatDamadgePopUpText(float damadge)
    {

        GameObject DamadgePopUpText = Instantiate(GameAssets.GetInstance().DamadgePopUp.gameObject);
        DamadgePopUpXpositionEdge = gameObject.transform.position.x + UnityEngine.Random.Range(-1.5f, 1.5f);
        DamadgePopUpYpositionEdge = gameObject.transform.position.y - 2;
        DamadgePopUpText.transform.position = new Vector3(DamadgePopUpXpositionEdge, DamadgePopUpYpositionEdge, gameObject.transform.position.z);
        DamadgePopUpText.GetComponent<TextMeshPro>().text = damadge.ToString("F0");
        DamadgePopUp popup = new DamadgePopUp(DamadgePopUpText, DamadgePopUpYpositionEdge);
        DamadgePopUps.Add(popup);
    }
    private void DamadgePopUpsHandler()
    {
        for (int i = 0; i < DamadgePopUps.Count; i++)
        {
            DamadgePopUp popup = DamadgePopUps[i];
            popup.TextHnadler();
            if (popup.GetYPosition() > popup.YpositionSpawn + 1f)
            {
                DamadgePopUps.RemoveAt(i);
                popup.DestroyText();
                i--;
            }
        }
    }
    private void FixedUpdate()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, MeteorCollider.radius);

        if (hit.tag != null  && LaserManager.GetInstance().GetIsLaserActive())
        {
            if (hit.tag== "LaserRed")
            {
                CollisionPowerName = "laserRed";
            }
            else if (hit.tag == "LaserGreen")
            {
                CollisionPowerName = "laserGreen";
            }
            else if (hit.tag == "LaserBlue")
            {
                CollisionPowerName = "laserBlue";
            }
            else if (hit.tag == "shield")
            {
                CollisionPowerName = "shield";
            }
            IsCollierWithPowr = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "LaserRed" || collision.tag == "LaserGreen" || collision.tag == "LaserBlue" || collision.tag == "shield")
        {
            IsCollierWithPowr = false;
            CollisionPowerName = null;
        }
    }



    [Serializable]
    public class DamadgePopUp
    {
        private float DamadgePopUptimer = .5f;
        private Color DamadgePopUptextColor;
        private float TextFontSize;
        private float DamadgePopUpMoveSpeed = 2;
        private float DamadgePopUpfadeDuration = .5f;
        public float YpositionSpawn ;
        [SerializeField]private GameObject Text;
        private TextMeshPro DamadgePopUpText;
        public DamadgePopUp(GameObject text,float YpositionSpawn)
        {
            Text = text;
            this.YpositionSpawn = YpositionSpawn;
        }
        public void TextHnadler()
        {

            Text.transform.position += Vector3.up * DamadgePopUpMoveSpeed * Time.deltaTime;
        }
        public float GetYPosition()
        {
            return Text.transform.position.y;
        }
        public void DestroyText()
        {
            Destroy(Text);
        }
    }

}
