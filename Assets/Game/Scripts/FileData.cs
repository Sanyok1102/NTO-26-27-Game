public enum ThreatType { None, Virus, ZipBomb }
public enum Extention {PDF, DOC, DOCX, MP3, None}

public class FileData
{
    public int id;
    public int seed;
    public FileType type;

    public string fileName;
    public Extention extension;
    public string extensionn;
    public string path;
    public string lastModified;
    public float sizeKB;
    public string source;
    public string protocol;
    public bool secureProtocol;
    public int priority = 1;
    
    public bool hasPassword;
    public string password;
    public string senderNote;
    public string unpackedSize;

    public ThreatType threat;
    public bool IsThreat => threat != ThreatType.None;
    
    public bool checkDone;
    public string evidence;

    public string SizeText => SizeUtil.Format(sizeKB);
    public string ProtocolText => $"{protocol} ({(secureProtocol ? "защищённый" : "незащищённый")})";
}

public static class SizeUtil
{
    public static string Format(float kb)
    {
        if (kb < 1f) return $"{kb * 1024f:0} Б";
        if (kb < 1024f) return $"{kb:0.#} КБ";
        float mb = kb / 1024f;
        if (mb < 1024f) return $"{mb:0.#} МБ";
        return $"{mb / 1024f:0.##} ГБ";
    }
}