using System;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class Character
{
    public string name;
    public Color textColor;
    public Sprite image;
    public AudioClip[] voice;
    public float speakerPitch = 1;
}
