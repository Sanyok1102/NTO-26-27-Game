public class MP3MiniGame : MiniGame
{
    public AudioWaveGenerator Generator;
    
    public override void Begin(FileData file)
    {
        Generator.GenerateWaveScale();
        if (file.IsThreat) Generator.InjectVirusWave();
    }

    public override string GetEvidence()
    {
        return "Аудиоволна была просмотрена";
    }
}
