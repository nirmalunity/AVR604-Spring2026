using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class SoundEffectHandler : MonoBehaviour
{
    [SerializeField]
    private List<AudioClip> m_audioClips;

    [SerializeField]
    private Vector2 m_minMaxPitch;

    [SerializeField]
    private List<AudioSource> m_audioSources;

    public void Play()
    {
        AudioSource source = m_audioSources[0];

        if (!source.isPlaying)
        {
            source = m_audioSources[1];
        }

        int index = Random.Range(0, m_audioClips.Count);
        AudioClip audioClip = m_audioClips[index];
        source.generator = audioClip;
        source.pitch = Random.Range(m_minMaxPitch.x, m_minMaxPitch.y);
        source.Play();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
