using UnityEngine;

namespace RogueAction2D
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class DarkFairyTaleMusic : MonoBehaviour
    {
        public static bool MusicEnabled = false;

        public enum MusicProfile
        {
            ForestLament = 0,
            CottageDirge = 1,
        }

        private const int SampleRate = 44100;
        private const float ClipLengthSeconds = 56f;

        [SerializeField] private MusicProfile profile = MusicProfile.ForestLament;

        private static AudioClip _forestClip;
        private static AudioClip _cottageClip;
        private AudioSource _audioSource;

        public void SetProfile(MusicProfile value)
        {
            if (profile == value)
            {
                return;
            }

            profile = value;
            EnsurePlaying();
        }

        public void EnsurePlaying()
        {
            _audioSource ??= GetComponent<AudioSource>();
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
            }

            if (!MusicEnabled)
            {
                _audioSource.Stop();
                _audioSource.clip = null;
                return;
            }

            ConfigureSource(_audioSource);

            AudioClip targetClip = GetClipForProfile(profile);
            if (_audioSource.clip != targetClip)
            {
                _audioSource.clip = targetClip;
            }

            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }

        private void Awake()
        {
            EnsurePlaying();
        }

        private void OnEnable()
        {
            EnsurePlaying();
        }

        private static void ConfigureSource(AudioSource source)
        {
            source.playOnAwake = true;
            source.loop = true;
            source.spatialBlend = 0f;
            source.volume = 0.2f;
            source.priority = 32;
            source.dopplerLevel = 0f;
        }

        private AudioClip GetClipForProfile(MusicProfile musicProfile)
        {
            switch (musicProfile)
            {
                case MusicProfile.CottageDirge:
                    _cottageClip ??= BuildClip(MusicProfile.CottageDirge);
                    ConfigureSourceForProfile(_audioSource, MusicProfile.CottageDirge);
                    return _cottageClip;

                case MusicProfile.ForestLament:
                default:
                    _forestClip ??= BuildClip(MusicProfile.ForestLament);
                    ConfigureSourceForProfile(_audioSource, MusicProfile.ForestLament);
                    return _forestClip;
            }
        }

        private static void ConfigureSourceForProfile(AudioSource source, MusicProfile musicProfile)
        {
            if (source == null)
            {
                return;
            }

            switch (musicProfile)
            {
                case MusicProfile.CottageDirge:
                    source.volume = 0.18f;
                    source.pitch = 0.93f;
                    source.priority = 28;
                    break;

                case MusicProfile.ForestLament:
                default:
                    source.volume = 0.22f;
                    source.pitch = 1f;
                    source.priority = 32;
                    break;
            }
        }

        private static AudioClip BuildClip(MusicProfile musicProfile)
        {
            int frames = Mathf.RoundToInt(ClipLengthSeconds * SampleRate);
            float[] samples = new float[frames * 2];

            float[] droneNotes;
            float[] motifTimes;
            float[] motifNotes;
            float baseVolume;
            float pulseStrength;

            switch (musicProfile)
            {
                case MusicProfile.CottageDirge:
                    droneNotes = new[]
                    {
                        98f,
                        110f,
                        92.5f,
                        123.47f,
                        98f,
                        87.31f,
                        92.5f,
                        82.41f,
                    };
                    motifTimes = new[]
                    {
                        1.2f,
                        3.6f,
                        6.2f,
                        8.8f,
                        11.6f,
                        14.2f,
                    };
                    motifNotes = new[]
                    {
                        392f,
                        349.23f,
                        311.13f,
                        392f,
                        466.16f,
                        349.23f,
                    };
                    baseVolume = 0.38f;
                    pulseStrength = 1.32f;
                    break;

                case MusicProfile.ForestLament:
                default:
                    droneNotes = new[]
                    {
                        146.83f,
                        174.61f,
                        130.81f,
                        164.81f,
                        146.83f,
                        123.47f,
                        130.81f,
                        116.54f,
                    };
                    motifTimes = new[]
                    {
                        0.85f,
                        2.45f,
                        4.8f,
                        6.15f,
                        9.1f,
                        10.9f,
                        13.4f,
                        15.1f,
                    };
                    motifNotes = new[]
                    {
                        587.33f,
                        698.46f,
                        523.25f,
                        466.16f,
                        587.33f,
                        523.25f,
                        392f,
                        440f,
                    };
                    baseVolume = 0.42f;
                    pulseStrength = 1f;
                    break;
            }

            for (int frame = 0; frame < frames; frame++)
            {
                float time = frame / (float)SampleRate;
                float cycle32 = time % 32f;
                float cycle16 = time % 16f;
                int stepIndex = Mathf.FloorToInt(cycle32 / 4f) % droneNotes.Length;
                float stepTime = (cycle32 - stepIndex * 4f) / 4f;
                float currentNote = droneNotes[stepIndex];
                float nextNote = droneNotes[(stepIndex + 1) % droneNotes.Length];
                float root = Mathf.Lerp(currentNote, nextNote, SmoothStep01(stepTime));
                float fifth = root * 1.4983f;
                float sub = root * 0.5f;

                float drone =
                    WarmOsc(root, time) * 0.22f +
                    WarmOsc(sub, time + 0.08f) * 0.17f +
                    WarmOsc(fifth * 0.5f, time + 0.21f) * 0.08f;

                float wind = Whisper(time) * (0.02f + 0.012f * (0.5f + 0.5f * Mathf.Sin(time * 0.18f)));
                float pulse = WitchPulse(cycle32, time) * pulseStrength;

                float motif = 0f;
                float motifPan = 0f;
                for (int i = 0; i < motifTimes.Length; i++)
                {
                    float loweredNote = musicProfile == MusicProfile.CottageDirge ? motifNotes[i] * 0.78f : motifNotes[i] * 0.52f;
                    float note = MusicBoxNote(cycle16, motifTimes[i], musicProfile == MusicProfile.CottageDirge ? 2.2f : 1.9f, loweredNote);
                    float noteWeight = musicProfile == MusicProfile.CottageDirge ? 0.02f : 0.028f;
                    motif += note * noteWeight;
                    motifPan += note * ((i % 2 == 0) ? -0.03f : 0.03f);
                }

                float shimmer = musicProfile == MusicProfile.CottageDirge
                    ? 0.0018f * Mathf.Sin(time * 0.18f + 2.2f)
                    : 0.0025f * Mathf.Sin(time * 0.24f + 1.7f);

                float lament = musicProfile == MusicProfile.CottageDirge
                    ? GraveLament(time, cycle32) * 0.055f
                    : ForestLullabyGhost(time, cycle32) * 0.04f;

                float baseSignal = (drone + wind + pulse + motif + shimmer + lament) * baseVolume;
                float stereoSwing = 0.03f * Mathf.Sin(time * 0.09f) + motifPan * 0.04f;

                float left = Mathf.Clamp(baseSignal * (1f - stereoSwing), -0.95f, 0.95f);
                float right = Mathf.Clamp(baseSignal * (1f + stereoSwing), -0.95f, 0.95f);

                int sampleIndex = frame * 2;
                samples[sampleIndex] = left;
                samples[sampleIndex + 1] = right;
            }

            ApplyEdgeBlend(samples, Mathf.RoundToInt(SampleRate * 0.12f));

            string clipName = musicProfile == MusicProfile.CottageDirge ? "DarkFairyTaleCottage" : "DarkFairyTaleForest";
            AudioClip clip = AudioClip.Create(clipName, frames, 2, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static void ApplyEdgeBlend(float[] data, int blendFrames)
        {
            int totalFrames = data.Length / 2;
            blendFrames = Mathf.Clamp(blendFrames, 8, totalFrames / 8);

            for (int i = 0; i < blendFrames; i++)
            {
                float blend = i / (float)(blendFrames - 1);
                int startIndex = i * 2;
                int endIndex = (totalFrames - blendFrames + i) * 2;

                float startLeft = data[startIndex];
                float startRight = data[startIndex + 1];
                float endLeft = data[endIndex];
                float endRight = data[endIndex + 1];

                float mixedLeft = Mathf.Lerp(startLeft, endLeft, 0.5f);
                float mixedRight = Mathf.Lerp(startRight, endRight, 0.5f);

                data[startIndex] = Mathf.Lerp(startLeft, mixedLeft, 0.45f + blend * 0.2f);
                data[startIndex + 1] = Mathf.Lerp(startRight, mixedRight, 0.45f + blend * 0.2f);
                data[endIndex] = Mathf.Lerp(endLeft, mixedLeft, 0.55f + (1f - blend) * 0.15f);
                data[endIndex + 1] = Mathf.Lerp(endRight, mixedRight, 0.55f + (1f - blend) * 0.15f);
            }
        }

        private static float WarmOsc(float frequency, float time)
        {
            float fundamental = Mathf.Sin(2f * Mathf.PI * frequency * time);
            float detuned = Mathf.Sin(2f * Mathf.PI * frequency * 1.0015f * time + 0.3f) * 0.2f;
            float overtone = Mathf.Sin(2f * Mathf.PI * frequency * 2.01f * time + 0.75f) * 0.02f;
            float upper = 0f;
            return (fundamental + detuned + overtone + upper) * 0.56f;
        }

        private static float Whisper(float time)
        {
            float lowNoise = (Mathf.PerlinNoise(time * 0.12f, 0.24f) - 0.5f) * 2f;
            float slowGate = 0.6f + 0.4f * Mathf.Sin(time * 0.12f + 0.8f);
            return lowNoise * slowGate * 0.28f;
        }

        private static float WitchPulse(float cycleTime, float time)
        {
            float pulse = 0f;
            float[] beats = { 1.4f, 9.6f, 17.8f, 26.2f };
            for (int i = 0; i < beats.Length; i++)
            {
                float delta = cycleTime - beats[i];
                if (delta < 0f || delta > 0.62f)
                {
                    continue;
                }

                float envelope = Mathf.Exp(-delta * 6.5f) * Mathf.Clamp01(delta / 0.03f);
                pulse += Mathf.Sin(2f * Mathf.PI * 62f * delta + Mathf.Sin(time * 0.4f) * 0.3f) * envelope * 0.045f;
            }

            return pulse;
        }

        private static float MusicBoxNote(float cycleTime, float startTime, float duration, float frequency)
        {
            if (cycleTime < startTime || cycleTime > startTime + duration)
            {
                return 0f;
            }

            float noteTime = cycleTime - startTime;
            float attack = Mathf.Clamp01(noteTime / 0.018f);
            float decay = Mathf.Exp(-noteTime * 3.2f);
            float body = Mathf.Sin(2f * Mathf.PI * frequency * noteTime);
            float bell = Mathf.Sin(2f * Mathf.PI * frequency * 1.35f * noteTime + 0.4f) * 0.04f;
            return (body + bell) * attack * decay * 0.48f;
        }

        private static float ForestLullabyGhost(float time, float cycleTime)
        {
            float phraseA = MusicBoxNote(cycleTime, 18.4f, 2.6f, 220f);
            float phraseB = MusicBoxNote(cycleTime, 22.2f, 2.8f, 233.08f);
            float phraseC = MusicBoxNote(cycleTime, 26.6f, 3f, 196f);
            return (phraseA + phraseB + phraseC) * (0.58f + 0.2f * Mathf.Sin(time * 0.07f + 1.1f));
        }

        private static float GraveLament(float time, float cycleTime)
        {
            float phraseA = MusicBoxNote(cycleTime, 4.8f, 3.6f, 220f);
            float phraseB = MusicBoxNote(cycleTime, 11.4f, 4.2f, 246.94f);
            float phraseC = MusicBoxNote(cycleTime, 19.8f, 3.8f, 196f);
            float lowChoir = Mathf.Sin(2f * Mathf.PI * 164.81f * time + 0.8f) * 0.14f;
            return ((phraseA + phraseB + phraseC) * 0.82f) + lowChoir * (0.4f + 0.3f * Mathf.Sin(time * 0.17f));
        }

        private static float SmoothStep01(float value)
        {
            value = Mathf.Clamp01(value);
            return value * value * (3f - 2f * value);
        }
    }
}
