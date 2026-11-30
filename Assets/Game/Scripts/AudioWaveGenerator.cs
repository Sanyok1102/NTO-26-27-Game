using System;
using UnityEngine;

[Serializable]
public struct VirusWave
{
    [Range(0f, 1f)] public float[] Wave;
}

public class AudioWaveGenerator : MonoBehaviour
{
    private RectTransform[] WaveParts;
    public float MainMultiplier;
    public float OffsetMultiplier;
    public VirusWave[] VirusWaves;

    private void Awake()
    {
        WaveParts = new RectTransform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            WaveParts[i] = transform.GetChild(i).GetComponent<RectTransform>();
        }
    }

    public void GenerateWaveScale()
    {
        if (WaveParts == null) return;
        
        float randomSeed = UnityEngine.Random.Range(0f, 1000f);

        for (int i = 0; i < WaveParts.Length; i++)
        {
            float offset = i * OffsetMultiplier;
            float noise = Mathf.PerlinNoise1D(randomSeed + offset) * MainMultiplier;
            WaveParts[i].sizeDelta = new Vector2(WaveParts[i].sizeDelta.x, noise);
        }
    }

    public void InjectVirusWave()
    {
        if (VirusWaves == null || VirusWaves.Length == 0 || WaveParts == null) return;
        
        VirusWave chosenVirus = VirusWaves[UnityEngine.Random.Range(0, VirusWaves.Length)];
        if (chosenVirus.Wave == null || chosenVirus.Wave.Length == 0) return;
        
        if (chosenVirus.Wave.Length > WaveParts.Length) return;
        
        int maxStartIndex = WaveParts.Length - chosenVirus.Wave.Length;
        int startIndex = UnityEngine.Random.Range(0, maxStartIndex + 1);
        
        for (int j = 0; j < chosenVirus.Wave.Length; j++)
        {
            float height = chosenVirus.Wave[j] * MainMultiplier;
            RectTransform targetBar = WaveParts[startIndex + j];
            targetBar.sizeDelta = new Vector2(targetBar.sizeDelta.x, height);
        }
    }
}
