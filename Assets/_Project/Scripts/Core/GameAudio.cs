using UnityEngine;
using UnityEngine.Audio;

namespace MergeBlast
{
    [DefaultExecutionOrder(-50)]
    public sealed class GameAudio : MonoBehaviour
    {
        internal enum Cue { Shot, Hit, Destroy, Merge, Overload, Ricochet, Bomb, Miss, Shield, Damage, Click, Purchase, Victory, Defeat }

        private const string AudioPath = "MergeBlast/Audio/";
        private const int VoiceCount = 8;
        private const int UiVoiceCount = 2;
        private static GameAudio _current;
        private readonly AudioSource[] _voices = new AudioSource[VoiceCount];
        private readonly float[] _until = new float[VoiceCount];
        private readonly float[] _lastCue = new float[14];
        private readonly AudioClip[] _clips = new AudioClip[14];
        private AudioSource _music;
        private AudioClip _menu;
        private AudioClip _battle;
        private float _musicTarget;

        private void Awake()
        {
            _current = this;
            var mixer = Resources.Load<AudioMixer>("MergeBlast/MainAudio");
            _menu = Resources.Load<AudioClip>(AudioPath + "Menu");
            _battle = Resources.Load<AudioClip>(AudioPath + "neon_sign_circuit_bpm145");
            _music = CreateSource(mixer, "Music");
            _music.loop = true;
            for (int i = 0; i < _voices.Length; i++)
                _voices[i] = CreateSource(mixer, i < UiVoiceCount ? "UI SFX" : "Gameplay SFX");
            for (int i = 0; i < _clips.Length; i++)
            {
                var cue = (Cue)i;
                _clips[i] = Resources.Load<AudioClip>(AudioPath + (cue == Cue.Click ? nameof(Cue.Hit) : cue.ToString()));
                _lastCue[i] = float.NegativeInfinity;
            }
        }

        private AudioSource CreateSource(AudioMixer mixer, string group)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            if (mixer)
            {
                var groups = mixer.FindMatchingGroups(group);
                if (groups.Length > 0)
                    source.outputAudioMixerGroup = groups[0];
            }
            return source;
        }

        internal static void SetBattleMusic(bool battle)
        {
            if (_current)
                _current.ChangeMusic(battle && _current._battle ? _current._battle : _current._menu);
        }

        private void ChangeMusic(AudioClip clip)
        {
            if (!clip || (_music.clip == clip && _music.isPlaying))
                return;
            _music.clip = clip;
            _music.volume = 0f;
            _musicTarget = .22f;
            _music.Play();
        }

        private void Update() =>
            _music.volume = Mathf.MoveTowards(_music.volume, _musicTarget, Time.unscaledDeltaTime * .85f);

        internal static void Play(Cue cue)
        {
            if (_current)
                _current.PlayCue(cue);
        }

        private void PlayCue(Cue cue)
        {
            int index = (int)cue;
            var clip = _clips[index];
            float now = Time.unscaledTime;
            float interval = cue switch { Cue.Shot => .10f, Cue.Hit => .09f, Cue.Ricochet => .10f, _ => 0f };
            if (!clip || now - _lastCue[index] < interval)
                return;
            bool ui = cue >= Cue.Click;
            int first = ui ? 0 : UiVoiceCount;
            int end = ui ? UiVoiceCount : VoiceCount;
            int voice = first;
            for (int i = first + 1; i < end; i++)
                if (_until[i] < _until[voice])
                    voice = i;
            bool priority = cue is Cue.Overload or Cue.Bomb or Cue.Miss or Cue.Damage or Cue.Purchase or Cue.Victory or Cue.Defeat;
            if (!priority && _until[voice] > now)
                return;
            float gain = cue switch
            {
                Cue.Shot => .15f,
                Cue.Hit or Cue.Ricochet or Cue.Click => .22f,
                Cue.Overload or Cue.Bomb or Cue.Miss or Cue.Victory or Cue.Defeat => .57f,
                _ => .39f
            };
            var source = _voices[voice];
            source.clip = clip;
            source.volume = gain;
            source.Play();
            _until[voice] = now + clip.length;
            _lastCue[index] = now;
        }

        internal static void ClearBattle()
        {
            if (!_current)
                return;
            for (int i = UiVoiceCount; i < VoiceCount; i++)
            {
                _current._voices[i].Stop();
                _current._until[i] = 0f;
            }
            for (int i = 0; i < (int)Cue.Click; i++)
                _current._lastCue[i] = float.NegativeInfinity;
        }

        private void OnDestroy()
        {
            if (_current == this)
                _current = null;
        }
    }
}
