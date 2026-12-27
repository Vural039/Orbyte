using UnityEngine;

namespace Orbyte
{
    public class Sfx : MonoBehaviour
    {
        static Sfx instance;
        AudioSource effects, music;

        void Awake()
        {
            instance = this;
            effects = gameObject.AddComponent<AudioSource>();
            music = gameObject.AddComponent<AudioSource>();
            music.clip = Resources.Load<AudioClip>("Audio/muzik");
            music.loop = true;
            music.volume = 0.35f;
            Apply();
        }

        public static void Apply()
        {
            instance.effects.mute = !Progress.Get("sound", true);
            instance.music.mute = !Progress.Get("music", true);
            if (!instance.music.isPlaying) instance.music.Play();
        }

        public static void Play(string clip, float volume = 0.8f) =>
            instance.effects.PlayOneShot(Resources.Load<AudioClip>("Audio/" + clip), volume);
    }
}
