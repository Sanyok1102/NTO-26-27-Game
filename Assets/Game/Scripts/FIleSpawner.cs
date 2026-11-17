using System.Collections;
using UnityEngine;

public class FileSpawner : MonoBehaviour
{
    [SerializeField] private FileObject prefab;
    [SerializeField] private RectTransform container;
    [SerializeField] private FileData[] pool;
    [SerializeField] private float delayAfterDecision = 0.6f;
    [SerializeField] private float startOffset = 1400f;

    private void OnEnable() => G.events.FileDecided += OnDecided;
    private void OnDisable() => G.events.FileDecided -= OnDecided;

    private void Start() => SpawnNext();

    private void OnDecided(FileData file, Decision decision)
    {
        StopAllCoroutines();
        StartCoroutine(SpawnAfterDelay());
    }

    private IEnumerator SpawnAfterDelay()
    {
        yield return new WaitForSeconds(delayAfterDecision);
        SpawnNext();
    }

    private void SpawnNext()
    {
        FileData data = pool[Random.Range(0, pool.Length)];
        FileObject obj = Instantiate(prefab, container);
        obj.Init(data, new Vector2(-startOffset, 0f));
    }
}