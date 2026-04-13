using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static MeteorManager;

public class Level : MonoBehaviour
{
    private static Level instance;
    public static Level GetInstance() { return instance; }


    private const float InstantiateMeteorYPosition = 65f;
    private float MeteorSpawnInterval;
    private float GravityScaleIncreaser;
    private WaveMeteorNumber[] MeteorsNumberList;
    private level CurrentLevel;
    [SerializeField]private bool PassToTheNextWave;
    private int emptyMeteorTypes;
    private float timer;
    private Material textMaterial;
    private float timerBetweenWaves;
    private float timeBetweenWaves;
    private GameState gameState;
    public Wave wave;
    private enum GameState
    {
        Play,
        GameOver
    }
    private void InitialezMeteorNumberList()
    {
        MeteorsNumberList = new WaveMeteorNumber[8];
        MeteorsNumberList[0] = new()  { meteorType = MeteorType.meteorBrownBig, numberOfMeteors = 0 };
        MeteorsNumberList[1] = new()  { meteorType = MeteorType.meteorBrownMedium, numberOfMeteors = 0 };
        MeteorsNumberList[2] = new()  { meteorType = MeteorType.meteorBrownSmall, numberOfMeteors = 0 };
        MeteorsNumberList[3] = new()  { meteorType = MeteorType.meteorBrownVerySmall, numberOfMeteors = 0 };
        MeteorsNumberList[4] = new()  { meteorType = MeteorType.meteorGreyBig, numberOfMeteors = 0 };
        MeteorsNumberList[5] = new()  { meteorType = MeteorType.meteorGreyMedium, numberOfMeteors = 0 };
        MeteorsNumberList[6] = new()  { meteorType = MeteorType.meteorGreySmall, numberOfMeteors = 0 };
        MeteorsNumberList[7] = new()  { meteorType = MeteorType.meteorGreyVerySmall, numberOfMeteors = 0 };
    }
    private void Awake()
    {
        instance = this;

        gameState =GameState.Play;
        InitialezMeteorNumberList();
        CurrentLevel = new level() { CurrentWave = Wave.Wave1, NextWave = Wave.Wave2 };
        wave = CurrentLevel.CurrentWave;
        SetWaveData(CurrentLevel.CurrentWave);
        PassToTheNextWave = false;
        emptyMeteorTypes = 0;
        timer = .5f;
        timerBetweenWaves = 0f;
        timeBetweenWaves = 25f;
    }
    private void Start()
    {
        SapwnWaveText(CurrentLevel.CurrentWave);
        Rocket.GetInstance().GameOverEvent += LevelGameOver;
    }
    private void LevelGameOver(object sender, EventArgs e)
    {
        gameState = GameState.GameOver;
    }


    public enum Wave
    {
        Wave1,
        Wave2,
        Wave3,
        Wave4,
        Wave5
    }
    private void Update()
    {
        if (gameState == GameState.Play)
        {
            CurrentWaveTester();
            if (!PassToTheNextWave)
            {
                int i = UnityEngine.Random.Range(0, MeteorsNumberList.Length);
                if (MeteorsNumberList[i].numberOfMeteors > 0)
                {
                    if (timer < MeteorSpawnInterval)
                    {
                        timer += Time.deltaTime;
                    }
                    else
                    {
                        CreateMeteor(MeteorsNumberList[i].meteorType, UnityEngine.Random.Range(-90f, 90f), InstantiateMeteorYPosition, GravityScaleIncreaser);
                        MeteorsNumberList[i].numberOfMeteors--;
                        timer = 0f;
                    }

                }
            }
            if (PassToTheNextWave)
            {

                if (CurrentLevel.CurrentWave == Wave.Wave5)
                {
                    Debug.Log("You have completed all waves!");
                    return;
                }
                if (timerBetweenWaves < timeBetweenWaves) { timerBetweenWaves += Time.deltaTime; }


                else
                {
                    CurrentLevel.CurrentWave = CurrentLevel.NextWave;
                    CurrentLevel.NextWave = SetNextWave(CurrentLevel.CurrentWave);
                    SapwnWaveText(CurrentLevel.CurrentWave);
                    SetWaveData(CurrentLevel.CurrentWave);
                    PassToTheNextWave = false;
                    timerBetweenWaves = 0f;
                    wave = CurrentLevel.CurrentWave;
                }
            }

        }
        
    }
    private Wave SetNextWave(Wave wave)
    {
        switch (wave)
        {
            case Wave.Wave2:
                return Wave.Wave3;
            case Wave.Wave3:
                return Wave.Wave4;
            case Wave.Wave4:
                return Wave.Wave5;
            case Wave.Wave5:
                return Wave.Wave5;
            default:
                return Wave.Wave2;
        }
    }
    private void CurrentWaveTester()
    {
        for (int i = 0; i < MeteorsNumberList.Length; i++)
        {
            if (MeteorsNumberList[i].numberOfMeteors == 0)
            {
                emptyMeteorTypes++;
            }
        }
        if (emptyMeteorTypes == MeteorsNumberList.Length)
        {
            PassToTheNextWave = true;
        }
        else { emptyMeteorTypes = 0; }

    }
    private void SapwnWaveText(Wave wave)
    {
        GameObject waveTextTransform = Instantiate(GameAssets.GetInstance().WaveText.gameObject, new Vector3(0, 0, 0), Quaternion.identity);
        TextMeshPro tmpText = waveTextTransform.GetComponent<TextMeshPro>();
        tmpText.text = wave.ToString();
        textMaterial = tmpText.fontMaterial;
        StartCoroutine(HideText());
    }
    IEnumerator HideText()
    {
        float duration = 4f;
        float start = 0f;
        float end = -1f;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float value = Mathf.Lerp(start, end, t);
            textMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, value);
            yield return null;
        }


    }



    private void CreateMeteor(MeteorType type, float Xposition, float Yposition,float GravityScaleIncreaser)
    {
        Meteor meteorPrefab = null;
        for (int i = 0; i < GameAssets.GetInstance().meteors.Length; i++)
        {
            if (GameAssets.GetInstance().meteors[i].GetMeteorType() == type)
            {
                meteorPrefab = GameAssets.GetInstance().meteors[i];
            }
        }
        Instantiate(meteorPrefab.GetMeteorTransform().gameObject);
        meteorPrefab.GetMeteorTransform().position = new Vector3(Xposition, Yposition, 0);
        meteorPrefab.GetMeteorTransform().Rotate(new Vector3(0, 0, UnityEngine.Random.Range(0f, 360f)));
        Rigidbody2D meteorRb = meteorPrefab.GetMeteorTransform().GetComponent<Rigidbody2D>();
        meteorRb.gravityScale *= GravityScaleIncreaser;
    }
    private void SetWaveData(Wave wave)
    {
               switch (wave)
        {
            case Wave.Wave1:
                MeteorSpawnInterval = 1f;
                GravityScaleIncreaser = 1f;
                MeteorsNumberList[0].numberOfMeteors = 1;
                MeteorsNumberList[1].numberOfMeteors = 2;
                MeteorsNumberList[2].numberOfMeteors = 3;
                MeteorsNumberList[3].numberOfMeteors = 4;
                break;
            case Wave.Wave2:
                MeteorSpawnInterval = 1f;
                GravityScaleIncreaser = 1f;
                MeteorsNumberList[0].numberOfMeteors = 1;
                MeteorsNumberList[1].numberOfMeteors = 2;
                MeteorsNumberList[2].numberOfMeteors = 3;
                MeteorsNumberList[3].numberOfMeteors = 4;
                break;
            case Wave.Wave3:
                MeteorSpawnInterval = 1f;
                GravityScaleIncreaser = 1f;
                MeteorsNumberList[0].numberOfMeteors = 1;
                MeteorsNumberList[1].numberOfMeteors = 2;
                MeteorsNumberList[2].numberOfMeteors = 3;
                MeteorsNumberList[3].numberOfMeteors = 4;
                break;
            case Wave.Wave4:
                MeteorSpawnInterval = 1f;
                GravityScaleIncreaser = 1f;
                MeteorsNumberList[0].numberOfMeteors = 1;
                MeteorsNumberList[1].numberOfMeteors = 2;
                MeteorsNumberList[2].numberOfMeteors = 3;
                MeteorsNumberList[3].numberOfMeteors = 4;

                break;
            case Wave.Wave5:
                MeteorSpawnInterval = 1f;
                GravityScaleIncreaser = 1f;
                MeteorsNumberList[0].numberOfMeteors = 1;
                MeteorsNumberList[1].numberOfMeteors = 2;
                MeteorsNumberList[2].numberOfMeteors = 3;
                MeteorsNumberList[3].numberOfMeteors = 4;
                break;
        }
    }

    [Serializable]
    public class Meteor
    {
        [SerializeField] private Transform meteor;
        [SerializeField] private MeteorType Type;

        private Rigidbody2D MeteorRb;
        private CircleCollider2D MeteorCollider;

        public Meteor(MeteorType type, Transform meteor)
        {
            Type = type;
            this.meteor = meteor;
        }
        public MeteorType GetMeteorType()
        {
            return Type;
        }

        public Transform GetMeteorTransform()
        {
            return meteor;
        }
    }
    public class WaveMeteorNumber
    {
        public MeteorType meteorType;
        public int numberOfMeteors;
    }
    public class level
    {
        public Wave CurrentWave;
        public Wave NextWave;
    }
}









