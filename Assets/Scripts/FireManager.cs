using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireManager : MonoBehaviour
{
    [SerializeField] private GameObject[] BigFire;
    [SerializeField] private GameObject[] SmallFire;
    private const float ScaleMin=0.7f;
    [SerializeField] private float changeScaleSpeed = 0.01f;
    [SerializeField] private float UpdateFireSpeed = 0.1f;
    private bool BigFireIsActive;
    private float timer;
    [SerializeField]private float bigfireTime;
    private void Awake()
    {
        BigFireIsActive = false;
        timer = 0f;
        bigfireTime = 1f;
        for (int i = 0; i < BigFire.Length; i++)
        {
            GameObject bigFire=BigFire[i];
            bigFire.transform.localScale= new Vector3(0, 0, 0);
        }
    }
    private void Start()
    {
        Rocket.GetInstance().OnRocketJumped += Rocket_OnRocketJumped;
    }
    private void Update()
    {
        if (BigFireIsActive)
        {
            timer += Time.deltaTime;
            if (timer >= bigfireTime )
            {
                for (int i = 0; i < BigFire.Length; i++)
                {
                    
                    GameObject bigFire = BigFire[i];
                    Hide(bigFire);
                }
                for(int i =0;i < SmallFire.Length; i++)
                {
                    GameObject smallFire = SmallFire[i];
                    if (smallFire.transform.localScale.x < 1f)
                    {
                        smallFire.transform.localScale += new Vector3(0.01f, 0.01f, 0.01f) * UpdateFireSpeed*10;
                    }
                }

            }
        }
    }
    private void Rocket_OnRocketJumped(object sender, System.EventArgs e)
    {
        FireUpdate();
    }
    private void FireUpdate()
    {
        for (int i = 0; i < BigFire.Length; i++)
        {
            GameObject bigFire = BigFire[i];
            Show(bigFire);
        }
        for (int i = 0; i < SmallFire.Length; i++)
        {
            GameObject smallFire = SmallFire[i];
            smallFire.transform.localScale = new Vector3(0, 0, 0);
        }
    }
    private void ContorleFireScale(GameObject fire)
    {
        Debug.Log("ScaleMinWork");
        if (fire.transform.localScale.x <ScaleMin)
        {
            fire.transform.localScale += new Vector3(0.01f, 0.01f, 0.01f)*changeScaleSpeed;
        }
        else if (fire.transform.localScale.x>=1f)
        {
            fire.transform.localScale -= new Vector3(0.01f, 0.01f, 0.01f) * changeScaleSpeed;
        }
    }
    private void Show(GameObject fire)
    {
        if(fire.transform.localScale.x < 1f)
        {
            fire.transform.localScale = new Vector3(1f,1f,1f) ;
        }
        BigFireIsActive = true;
    }
    private void Hide(GameObject fire)
    {
        if (fire.transform.localScale.x > 0f)
        {
            fire.transform.localScale -= new Vector3(0.01f, 0.01f, 0.01f) * UpdateFireSpeed;
        }
        else
        {
            BigFireIsActive = false;
            timer = 0f;
        }
    }
}
