using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSpectrum : MonoBehaviour
{
    public static float[] samples = new float[512];
    public static float[] freqBands = new float[16];
    public static float[] bandBuffer;

    private float[] bufferDecrease;
    private bool played = false;

    private AudioSource audioSource;

    private void Awake() => audioSource = GetComponent<AudioSource>();

    private void Start()
    {
        bandBuffer = new float[freqBands.Length];
        bufferDecrease = new float[freqBands.Length];
    }

    private void Update()
    {
        if (!played && audioSource.clip != null && !audioSource.isPlaying)
        {
            audioSource.Play();
            played = true;
        }
        GetSpectrumAudioSource();
        MakeFrequencyBands();
        BandBuffer();
    }

    private void GetSpectrumAudioSource()
    {
        audioSource.GetSpectrumData(samples, 0, FFTWindow.Blackman);
    }

    private void BandBuffer()
    {
        for (int i = 0; i < freqBands.Length; i++)
        {
            if (freqBands[i] > bandBuffer[i])
            {
                bandBuffer[i] = freqBands[i];
                bufferDecrease[i] = 0.005f;
            }

            if (freqBands[i] < bandBuffer[i])
            {
                bandBuffer[i] -= bufferDecrease[i];
                bufferDecrease[i] *= 1.2f;
            }
        }
    }

    private void MakeFrequencyBands()
    {
        /*
         * 0 - 2
         * 1 - 4
         * 2 - 8
         * 3 - 16
         * 4 - 32
         * 5 - 64
         * 6 - 128
         * 7 - 256 +2
         * 512
         */

        int count = 0;

        for (int i = 0; i < freqBands.Length; i++)
        {
            float average = 0;
            //int sampleCount = (int)Mathf.Pow(2, i) * 2;
            int sampleCount = (int)(i * 3.6) + 1;

            if (i == (freqBands.Length - 1))
                sampleCount += 6;

            for (int j = 0; j < sampleCount; j++)
            {
                average += samples[count] * (count + 1);
                count++;
            }

            average /= count;

            freqBands[i] = average * 10;
        }
    }
}