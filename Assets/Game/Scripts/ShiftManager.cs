using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReportLine
{
    public int number;
    public string fileName;
    public Decision decision;
    public bool wasThreat;
    public string outcome;
}

public class ShiftReport
{
    public int day;
    public bool survived = true;
    public string failReason;
    public float infection;
    public float discomfort;
    public List<ReportLine> lines = new List<ReportLine>();
}

public class ShiftManager : MonoBehaviour
{
    private enum ShiftState { Idle, Arriving, Inspecting, Resolving, Ended }
    private enum EffectKind { Infection, Complaint }

    private class PendingEffect
    {
        public int triggerAt;
        public FileData source;
        public EffectKind kind;
        public float amount;
        public ReportLine line;
    }

    [SerializeField] private ShiftConfig config;
    [SerializeField] private float pauseBetweenFiles = 0.6f;
    [Tooltip("0 = случайный сид")]
    [SerializeField] private int seed;

    private readonly List<FileData> queue = new List<FileData>();
    private readonly List<PendingEffect> pending = new List<PendingEffect>();

    private System.Random rng;
    private ShiftReport report;
    private ShiftState state = ShiftState.Idle;
    private int nextIndex;
    private int resolved;
    private float infection;
    private float discomfort;

    private void OnEnable()
    {
        G.events.FileArrived += OnArrived;
        G.events.FileDecided += OnDecided;
        G.events.FileResolved += OnResolved;
        G.events.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        G.events.FileArrived -= OnArrived;
        G.events.FileDecided -= OnDecided;
        G.events.FileResolved -= OnResolved;
        G.events.GameOver -= OnGameOver;
    }

    private void Start() => StartShift();

    private void StartShift()
    {
        rng = seed != 0 ? new System.Random(seed) : new System.Random();

        queue.Clear();
        queue.AddRange(FileGenerator.GenerateShift(config, rng));
        pending.Clear();

        report = new ShiftReport { day = config.day };
        nextIndex = 0;
        resolved = 0;
        infection = 0f;
        discomfort = 0f;

        G.events.RaiseShiftStarted(config.day, queue.Count);
        SendNextFile();
    }

    private void SendNextFile()
    {
        if (state == ShiftState.Ended) return;

        if (nextIndex >= queue.Count)
        {
            EndShift();
            return;
        }

        state = ShiftState.Arriving;
        G.events.RaiseFileStarted(queue[nextIndex++]);
    }

    private void OnArrived(FileData file)
    {
        if (state == ShiftState.Arriving) state = ShiftState.Inspecting;
    }

    private void OnDecided(FileData file, Decision decision)
    {
        if (state == ShiftState.Ended) return;
        state = ShiftState.Resolving;

        bool mistake = file.IsThreat == (decision == Decision.Allow);

        var line = new ReportLine
        {
            number = report.lines.Count + 1,
            fileName = file.fileName,
            decision = decision,
            wasThreat = file.IsThreat,
            outcome = "Верно"
        };
        report.lines.Add(line);

        if (!mistake) return;

        bool missedThreat = file.IsThreat;
        line.outcome = missedThreat ? "Вирус пропущен" : "Безопасный файл удалён";

        int delay = rng.Next(config.effectDelayMin, config.effectDelayMax + 1);
        pending.Add(new PendingEffect
        {
            triggerAt = resolved + 1 + delay,
            source = file,
            kind = missedThreat ? EffectKind.Infection : EffectKind.Complaint,
            amount = missedThreat
                ? config.infectionPenalty
                : config.discomfortPenalty * (0.5f + 0.25f * file.priority),
            line = line
        });
    }

    private void OnResolved(FileData file, Decision decision)
    {
        if (state == ShiftState.Ended) return;

        resolved++;
        G.events.RaiseShiftProgress(resolved, queue.Count);

        bool last = resolved >= queue.Count;
        FireDueEffects(flushAll: last);
        if (state == ShiftState.Ended) return;

        if (last) EndShift();
        else StartCoroutine(NextAfterPause());
    }

    private IEnumerator NextAfterPause()
    {
        yield return new WaitForSeconds(pauseBetweenFiles);
        SendNextFile();
    }

    private void FireDueEffects(bool flushAll)
    {
        List<PendingEffect> due = pending.FindAll(e => flushAll || e.triggerAt <= resolved);

        foreach (PendingEffect effect in due)
        {
            pending.Remove(effect);
            Apply(effect);
            if (state == ShiftState.Ended) break;
        }
    }

    private void Apply(PendingEffect e)
    {
        string when = e.triggerAt <= resolved ? $"после файла №{resolved}" : "к концу смены";

        G.audio.PlaySFX("err");
        G.feel.ShakeLight();

        if (e.kind == EffectKind.Infection)
        {
            infection = Mathf.Clamp01(infection + e.amount);
            G.events.RaiseInfectionChanged(infection);
            //G.events.RaiseLogMessage($"Система: подозрительная активность. Источник: {e.source.fileName}");
            e.line.outcome = $"Вирус пропущен, проявился {when}";

            if (infection >= 1f) G.events.RaiseGameOver("Система заражена");
        }
        else
        {
            discomfort = Mathf.Clamp01(discomfort + e.amount);
            G.events.RaiseDiscomfortChanged(discomfort);
            //G.events.RaiseLogMessage($"Пользователь: куда пропал файл {e.source.fileName}?");
            e.line.outcome = $"Безопасный файл удалён, пользователь пожаловался {when}";

            if (discomfort >= 1f) G.events.RaiseGameOver("Пользователь потерял терпение");
        }
    }

    private void EndShift()
    {
        state = ShiftState.Ended;
        report.infection = infection;
        report.discomfort = discomfort;
        G.events.RaiseShiftEnded(report);
    }
    
    private void OnGameOver(string reason)
    {
        if (state == ShiftState.Ended) return;
        state = ShiftState.Ended;

        StopAllCoroutines();
        G.IsGameOver = true;
        G.SetPaused(true);

        report.survived = false;
        report.failReason = reason;
        report.infection = infection;
        report.discomfort = discomfort;
        G.events.RaiseShiftEnded(report);
    }
}