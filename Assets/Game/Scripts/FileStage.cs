using UnityEngine;

public class FileStage : MonoBehaviour
{
    [SerializeField] private RectTransform fileArea;
    [SerializeField] private FileObject filePrefab;
    [SerializeField] private float floorY = -60f;
    [SerializeField] private float edgeMargin = 160f;

    private FileObject current;

    private float EdgeX => fileArea.rect.width * 0.5f + edgeMargin;
    private float FallY => -(fileArea.rect.height * 0.5f + edgeMargin);

    private void OnEnable()
    {
        G.events.FileStarted += OnFileStarted;
        G.events.FileDecided += OnFileDecided;
    }

    private void OnDisable()
    {
        G.events.FileStarted -= OnFileStarted;
        G.events.FileDecided -= OnFileDecided;
    }

    private void OnFileStarted(FileData file)
    {
        FileObject obj = Instantiate(filePrefab, fileArea);
        obj.Init(file);
        current = obj;

        obj.Walk(new Vector2(-EdgeX, floorY), new Vector2(0f, floorY), () =>
        {
            obj.Settle();
            G.events.RaiseFileArrived(file);
        });
    }

    private void OnFileDecided(FileData file, Decision decision)
    {
        if (current == null) return;
        FileObject obj = current;
        current = null;

        if (decision == Decision.Allow)
            obj.Walk(new Vector2(0f, floorY), new Vector2(EdgeX, floorY), () => Finish(obj, file, decision));
        else
            obj.Drop(FallY, () => Finish(obj, file, decision));
    }

    private void Finish(FileObject obj, FileData file, Decision decision)
    {
        Destroy(obj.gameObject);
        G.events.RaiseFileResolved(file, decision);
    }
}