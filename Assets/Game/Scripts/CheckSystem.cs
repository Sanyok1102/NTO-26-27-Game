using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public enum CheckType { Checksum, RealType, Signature, ArchiveInfo, Unpack }

public class CheckSystem : MonoBehaviour
{
    [SerializeField] private Slider progressBar;
    [SerializeField] private float checkDuration = 1.5f;

    private FileData current;
    private bool busy;

    private void OnEnable()
    {
        G.events.FileSelected += OnSelected;
        G.events.FileDecided += OnDecided;
        G.events.CheckRequested += OnCheckRequested;
    }

    private void OnDisable()
    {
        G.events.FileSelected -= OnSelected;
        G.events.FileDecided -= OnDecided;
        G.events.CheckRequested -= OnCheckRequested;
    }

    private void OnSelected(FileData file) => current = file;
    private void OnDecided(FileData file, Decision d) => current = null;

    private void OnCheckRequested(CheckType type)
    {
        if (current == null || busy) return;
        StartCoroutine(Run(type, current));
    }

    private IEnumerator Run(CheckType type, FileData file)
    {
        busy = true;
        progressBar.value = 0f;
        progressBar.SetSmooth(1f, checkDuration, Ease.Linear);

        yield return new WaitForSeconds(checkDuration);

        busy = false;
        progressBar.value = 0f;
        if (current != file) yield break;

        Finish(type, file);
    }

    private void Finish(CheckType type, FileData f)
    {
        if (type == CheckType.Unpack && f.threat == ThreatType.ZipBomb)
        {
            G.feel.ShakeHard();
            G.events.RaiseGameOver($"Zip-бомба: архив распаковался в {f.unpackedSize}. Система не пережила.");
            return;
        }

        G.events.RaiseCheckCompleted(type, BuildReport(type, f));
    }

    private static string BuildReport(CheckType type, FileData f)
    {
        switch (type)
        {
            case CheckType.Checksum:
                return f.HasPublisherChecksum
                    ? $"Локальная сумма:\n{f.checksum}\nСумма на {f.publisherSite}:\n{f.publisherChecksum}"
                    : $"Сайт {f.publisherSite} недоступен. Сравнить нечего.";

            case CheckType.RealType:
                return $"Расширение: .{f.fileExtension}\nПо заголовку файла: {f.realType}";

            case CheckType.Signature:
                switch (f.signature)
                {
                    case SignatureState.Valid:   return "Цифровая подпись действительна.";
                    case SignatureState.Expired: return "Подпись просрочена.";
                    case SignatureState.Invalid: return "Подпись повреждена или подделана!";
                    default:                     return "Файл не подписан.";
                }

            case CheckType.ArchiveInfo:
                return f.isArchive
                    ? $"Размер архива: {f.SizeText}\nПосле распаковки: {f.unpackedSize}"
                    : "Это не архив.";

            case CheckType.Unpack:
                return f.isArchive
                    ? $"Распаковано без проблем.\nВнутри: {f.archiveContents}"
                    : "Это не архив, распаковывать нечего.";

            default:
                return "-";
        }
    }
}