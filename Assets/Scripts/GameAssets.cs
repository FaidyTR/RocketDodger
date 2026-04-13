using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameAssets : MonoBehaviour
{
    private static GameAssets instance;
    public static GameAssets GetInstance() { return instance; }

    private void Awake()
    {
        instance = this;
    }

    [SerializeField] public Level.Meteor[] meteors;

    public TextMeshPro DamadgePopUp;
    public TextMeshPro WaveText;

    public Transform DestroyMetorAnim;
}
