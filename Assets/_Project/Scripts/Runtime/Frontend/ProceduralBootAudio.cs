using UnityEngine;

namespace TrooperStudios.RulesOfEntry.Frontend
{
    /// <summary>
    /// Creates lightweight boot-sequence audio at runtime so Milestone 1A
    /// has a functional audio identity without external audio dependencies.
    /// </summary>
    internal static class ProceduralBootAudio
    {
        private const int SampleRate = 48000;

        public static AudioClip CreateStudioHit()
        {
            const float duration = 1.8f;
            int sampleCount = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)SampleRate;
                float envelope = Mathf.Exp(-3.8f * time);
                float low = Mathf.Sin(2f * Mathf.PI * 52f * time) * 0.72f;
                float sub = Mathf.Sin(2f * Mathf.PI * 31f * time) * 0.28f;
                float click = Mathf.Exp(-42f * time) * Mathf.Sin(2f * Mathf.PI * 180f * time);
                samples[i] = Mathf.Clamp((low + sub) * envelope + click * 0.16f, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("ROE_StudioHit", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip CreateTitleRise()
        {
            const float duration = 2.4f;
            int sampleCount = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[sampleCount];

            uint noiseState = 0x1234ABCDu;

            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)SampleRate;
                float normalized = time / duration;
                float frequency = Mathf.Lerp(58f, 164f, normalized * normalized);
                float tone = Mathf.Sin(2f * Mathf.PI * frequency * time);
                float envelope = Mathf.SmoothStep(0f, 1f, normalized) *
                                 Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.68f, 1f, normalized));

                noiseState = 1664525u * noiseState + 1013904223u;
                float noise = ((noiseState >> 9) / 8388607f) * 2f - 1f;
                float air = noise * Mathf.SmoothStep(0f, 1f, normalized) * 0.045f;

                samples[i] = Mathf.Clamp(tone * envelope * 0.2f + air, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("ROE_TitleRise", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public static AudioClip CreateAmbientBed()
        {
            const float duration = 8f;
            int sampleCount = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[sampleCount];

            uint noiseState = 0xA971F32Du;
            float smoothedNoise = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)SampleRate;

                noiseState = 1664525u * noiseState + 1013904223u;
                float noise = ((noiseState >> 9) / 8388607f) * 2f - 1f;
                smoothedNoise = Mathf.Lerp(smoothedNoise, noise, 0.0045f);

                float electricalHum = Mathf.Sin(2f * Mathf.PI * 60f * time) * 0.018f;
                float deepRoomTone = Mathf.Sin(2f * Mathf.PI * 36f * time) * 0.028f;

                samples[i] = Mathf.Clamp(smoothedNoise * 0.038f + electricalHum + deepRoomTone, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("ROE_AmbientBed", sampleCount, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
