using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private AudioSource musicSource;

    void Awake()
    {
        DontDestroyOnLoad(this);
        musicSource = GetComponent<AudioSource>();

    }
    // Start is called before the first frame update
    void Start()
    {
        musicSource.Play();
    }
}
