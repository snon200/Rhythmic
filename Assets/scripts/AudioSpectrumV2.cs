using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSpectrumV2 : MonoBehaviour
{
    public static float[] samples = new float[512];
    public static float[] freqBands = new float[2];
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
         * 0 - 128
         * 1 - 384
         * 512
         */

        int count = 0;

        for (int i = 0; i < freqBands.Length; i++)
        {
            float average = 0;
            int sampleCount = 128 + (256 * i);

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