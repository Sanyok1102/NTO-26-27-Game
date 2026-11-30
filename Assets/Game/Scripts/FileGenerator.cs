using System;
using System.Collections.Generic;

public static class FileGenerator
{
    private static readonly string[] BaseNames =
        { "report", "invoice", "contract", "photo", "meeting", "backup", "scan", "setup", "budget", "notes", "update" };

    private static readonly string[] GoodSources =
        { "mail.company.ru", "docs.partner.com", "cloud.office.ru", "update.vendor.com", "hr.company.ru" };

    private static readonly string[] BadSources =
        { "mail.cornpany.ru", "docs-partner.xyz", "cloud-offise.ru", "upd4te.vendor-dl.com", "free-files.top" };

    private static readonly string[] Passwords = { "1234", "qwerty", "letmein", "invoice2026", "password" };
    private static readonly string[] BombSizes = { "4.5 ПБ", "1.2 ПБ", "280 ТБ" };

    public static List<FileData> GenerateShift(ShiftConfig config, Random rng)
    {
        var list = new List<FileData>();
        for (int i = 0; i < config.fileCount; i++)
            list.Add(Generate(config, rng, i + 1));
        return list;
    }

    private static FileData Generate(ShiftConfig config, Random rng, int id)
    {
        FileType type = PickType(config, rng);
        bool infected = rng.NextDouble() < config.infectedChance;

        var file = new FileData
        {
            id = id,
            seed = rng.Next(),
            type = type,
            extension = PickExt(type.extensions, rng),
            priority = rng.Next(1, 4)
        };

        file.threat = !infected
            ? ThreatType.None
            : (type.isArchive && rng.NextDouble() < config.zipBombChance ? ThreatType.ZipBomb : ThreatType.Virus);

        file.fileName = infected ? $"{Pick(BaseNames, rng)}_{rng.Next(1, 100):00}.{file.extension}": $"{Pick(BaseNames, rng)}_{rng.Next(1, 100):00}";
        file.path = $"C:\\Downloads\\{file.fileName}";
        file.lastModified = DateTime.Now.AddDays(-rng.Next(1, 700)).ToString("dd.MM.yyyy");

file.threat = !infected
            ? ThreatType.None
            : (type.isArchive && rng.NextDouble() < config.zipBombChance ? ThreatType.ZipBomb : ThreatType.Virus);

        bool hasExtInName  = infected && rng.NextDouble() < 0.35;
        bool hasFutureDate = infected && rng.NextDouble() < 0.35; 
        bool insecure      = infected && rng.NextDouble() < 0.60;
        
        string baseName = $"{Pick(BaseNames, rng)}_{rng.Next(1, 100):00}";
        file.fileName = hasExtInName ? $"{baseName}.{file.extension.ToString().ToLower()}" : baseName;
        file.path = $"C:/Downloads/{file.fileName}";
        
        int daysOffset = hasFutureDate ? rng.Next(1, 365) : -rng.Next(1, 700);
        file.lastModified = DateTime.Now.AddDays(daysOffset).ToString("dd.MM.yyyy");
        
        if (file.threat == ThreatType.ZipBomb)
        {
            file.sizeKB = rng.Next(20, 80);
            file.unpackedSize = Pick(BombSizes, rng);
        }
        else
        {
            file.sizeKB = RollSize(type, rng, infected ? 0.5 : 0.0);
            if (type.isArchive)
                file.unpackedSize = SizeUtil.Format(file.sizeKB * (float)(2 + rng.NextDouble() * 4));
        }
        
        string[] pool = insecure ? type.insecureProtocols : type.secureProtocols;
        if (insecure && (pool == null || pool.Length == 0))
        {
            insecure = false;
            pool = type.secureProtocols;
        }
        file.protocol = Pick(pool, rng);
        file.secureProtocol = !insecure;
        
        bool badSource = infected && rng.NextDouble() < 0.5;
        file.source = Pick(badSource ? BadSources : GoodSources, rng);
        
        if (type.isArchive)
        {
            file.hasPassword = rng.NextDouble() < 0.5;
            if (file.hasPassword)
            {
                file.password = Pick(Passwords, rng);
                file.senderNote = $"Пароль от архива: {file.password}";
            }
        }

        return file;
    }

    private static FileType PickType(ShiftConfig config, Random rng)
    {
        float total = 0f;
        foreach (WeightedType w in config.types) total += Math.Max(0f, w.weight);

        double roll = rng.NextDouble() * total;
        foreach (WeightedType w in config.types)
        {
            roll -= Math.Max(0f, w.weight);
            if (roll <= 0) return w.type;
        }

        return config.types[config.types.Length - 1].type;
    }

    private static float RollSize(FileType type, Random rng, double outOfRangeChance)
    {
        double min = Math.Max(1f, type.minSizeKB);
        double max = Math.Max(min + 1, type.maxSizeKB);
        
        double size = Math.Exp(Math.Log(min) + rng.NextDouble() * (Math.Log(max) - Math.Log(min)));

        if (rng.NextDouble() < outOfRangeChance)
        {
            size = rng.NextDouble() < 0.5
                ? min * (0.1 + rng.NextDouble() * 0.4)
                : max * (1.5 + rng.NextDouble() * 2.0);
        }

        return (float)size;
    }

    private static string Pick(string[] array, Random rng)
    {
        return array != null && array.Length > 0 ? array[rng.Next(array.Length)] : "?";
    }
    
    private static Extention PickExt(Extention[] array, Random rng)
    {
        return array != null && array.Length > 0 ? array[rng.Next(array.Length)] : Extention.None;
    }
}