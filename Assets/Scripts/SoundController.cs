using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : MonoBehaviour
{
    [SerializeField] AudioSource sonido;
   
    public void PlaySonido(AudioClip audioclip)
    {

        sonido.PlayOneShot(audioclip);
    }
}
