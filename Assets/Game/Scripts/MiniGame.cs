using System;
using UnityEngine;

public abstract class MiniGame : MonoBehaviour
{
    public enum GameType
    {
        None,
        PdfGame,
        DocGame
    }
    
    public GameType GetGameType(FileData file)
    {
        var ext = file.extension;
        switch (ext)
        {
            case Extention.DOC: return GameType.DocGame;
            case Extention.PDF: return GameType.PdfGame;
            case Extention.DOCX: return GameType.DocGame;
            default: return GameType.None;
        }
    }

    [HideInInspector] public bool IsGameFileVirus;

    //public abstract void Begin(FileData file, Action<string> finish);
}