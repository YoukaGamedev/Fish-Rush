using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoSingleton<AudioManager>
{
    public AudioSource audioSource;
    [SerializeField] private List<AudioClip> audioClips;

    public void Tap() => audioSource.PlayOneShot(audioClips[0]);
}