// <copyright file="ScanSyncEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Applies submitted events exactly once: each event runs in its own transaction with its ledger row, and a refused event of an
/// offline queue is kept as a conflict or closed by the conflict policy of the device.
/// </summary>
/// <param name="workflows">The flows.</param>
/// <param name="logs">The ledger.</param>
/// <param name="devices">The devices.</param>
/// <param name="policies">The conflict policies.</param>
/// <param name="writer">The feedback writer.</param>
/// <param name="recorder">The event log.</param>
/// <param name="translator">The translator.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one engine.")]
public sealed class ScanSyncEngine(
    IEnumerable<IScanWorkflow> workflows,
    IRepository<WmsScanSyncLog> logs,
    IRepository<ScannerDevice> devices,
    ScanConflictPolicyReader policies,
    ScanFeedbackWriter writer,
    ScanEventRecorder recorder,
    ITranslator translator,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    };

    /// <summary>Submits one event.</summary>
    /// <param name="input">The event, already validated.</param>
    /// <param name="offline">Whether a refused event is kept as a conflict (the queue of a terminal).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What happened.</returns>
    public Task<ScanSubmitResultDto> SubmitAsync(ScanEventInput input, bool offline, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return SubmitCoreAsync(input, offline, cancellationToken);
    }

    /// <summary>Applies a conflicting event again.</summary>
    /// <param name="log">The event.</param>
    /// <param name="close">Closes the event with the new outcome, in the transaction of the step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The refusal when it is refused again, else null.</returns>
    public Task<ScanConflictDto?> RetryAsync(WmsScanSyncLog log, Action<WmsScanSyncLog, string> close, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(close);
        return RetryCoreAsync(log, close, cancellationToken);
    }

    private static ScanSubmitResultDto Result(
        Attempt attempt,
        string status,
        ScanOutcomeDto outcome,
        ScanConflictDto? conflict,
        ScanAutoResolutionDto? resolution) =>
        new(attempt.Uuid, attempt.Sequence, status, AlreadyProcessed: false, outcome, conflict, resolution);

    private static string Cut(string text) => text.Length > 500 ? text[..500] : text;

    private static ScanConflictDto? Conflict(WmsScanSyncLog log) =>
        string.Equals(log.Status, WmsScanSyncStatuses.Conflict, StringComparison.Ordinal)
            ? new ScanConflictDto(log.ConflictCode ?? string.Empty, log.ConflictMessage ?? string.Empty)
            : null;

    private static ScanSubmitResultDto Replay(WmsScanSyncLog log) => new(
        log.ClientEventUuid,
        log.SequenceNumber,
        log.Status,
        AlreadyProcessed: true,
        log.Result is null ? null : JsonSerializer.Deserialize<JsonElement>(log.Result),
        Conflict(log),
        log.AutoResolutionPolicy is { } policy ? new ScanAutoResolutionDto(policy, log.ResolutionNote ?? string.Empty, log.ConflictCode) : null);

    private async Task<ScanConflictDto?> RetryCoreAsync(WmsScanSyncLog log, Action<WmsScanSyncLog, string> close, CancellationToken cancellationToken)
    {
        var data = JsonSerializer.Deserialize<ScanFlowData>(log.Payload, Json)!;
        var workflow = workflows.First(w => string.Equals(w.Workflow, log.Workflow, StringComparison.Ordinal));
        try
        {
            var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaction.ConfigureAwait(false))
            {
                var context = new ScanCommitContext(log.DeviceUid, log.ClientEventUuid, log.Id);
                var verdict = await workflow.CommitAsync(data, context, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                var outcome = await writer.OutcomeAsync(verdict, cancellationToken).ConfigureAwait(false);
                close(log, JsonSerializer.Serialize(outcome, Json));
                logs.Update(log);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                return null;
            }
        }
        catch (DomainException refusal)
        {
            unitOfWork.DiscardChanges();
            var (code, message, _) = await DescribeAsync(refusal, cancellationToken).ConfigureAwait(false);
            return new ScanConflictDto(code, message);
        }
    }

    private async Task<ScanSubmitResultDto> SubmitCoreAsync(ScanEventInput input, bool offline, CancellationToken cancellationToken)
    {
        var attempt = new Attempt(
            input,
            input.Payload! with { DeviceUid = input.DeviceUid },
            input.ScannedAt?.ToUniversalTime() ?? clock.UtcNow,
            Stopwatch.GetTimestamp());
        if (await FindAsync(attempt.Uuid, cancellationToken).ConfigureAwait(false) is { } stored)
        {
            return Replay(stored);
        }

        try
        {
            if (offline)
            {
                await EnsureNotStaleAsync(attempt, cancellationToken).ConfigureAwait(false);
            }

            var outcome = await ApplyAsync(attempt, attempt.Data, (log, json) => log.Complete(json, clock.UtcNow), cancellationToken).ConfigureAwait(false);
            await RecordAsync(attempt, outcome.Feedback, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Result(attempt, WmsScanSyncStatuses.Processed, outcome, conflict: null, resolution: null);
        }
        catch (DomainException refusal)
        {
            unitOfWork.DiscardChanges();

            // Another submission of the same event may have won the race.
            var winner = await FindAsync(attempt.Uuid, cancellationToken).ConfigureAwait(false);
            return winner is not null ? Replay(winner) : await RefusedAsync(attempt, refusal, offline, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<WmsScanSyncLog?> FindAsync(string uuid, CancellationToken cancellationToken) =>
        (await logs.ListAsync(l => l.ClientEventUuid == uuid, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<WmsScanSyncLog> NewLogAsync(Attempt attempt, CancellationToken cancellationToken)
    {
        var uid = attempt.Input.DeviceUid!;
        var device = (await devices.ListAsync(d => d.DeviceUid == uid, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new WmsScanSyncLog
        {
            DeviceId = device?.Id,
            DeviceUid = uid,
            UserId = currentUser.UserId,
            ClientEventUuid = attempt.Uuid,
            SequenceNumber = attempt.Sequence,
            Workflow = attempt.Input.Workflow!,
            Operation = attempt.Input.Operation ?? "commit",
            SubjectKey = ScanSubjectKey.For(attempt.Input.Workflow!, attempt.Data),
            Payload = JsonSerializer.Serialize(attempt.Data, Json),
            ScannedAt = attempt.ScannedAt,
        };
    }

    private async Task<ScanOutcomeDto> ApplyAsync(Attempt attempt, ScanFlowData data, Action<WmsScanSyncLog, string> finish, CancellationToken cancellationToken)
    {
        var workflow = workflows.First(w => string.Equals(w.Workflow, attempt.Input.Workflow, StringComparison.Ordinal));
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var log = await NewLogAsync(attempt, cancellationToken).ConfigureAwait(false);
            await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var context = new ScanCommitContext(attempt.Input.DeviceUid!, attempt.Uuid, log.Id);
            var verdict = await workflow.CommitAsync(data, context, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var outcome = await writer.OutcomeAsync(verdict, cancellationToken).ConfigureAwait(false);
            finish(log, JsonSerializer.Serialize(outcome, Json));
            logs.Update(log);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return outcome;
        }
    }

    private Task RecordAsync(Attempt attempt, ScanFeedbackDto feedback, CancellationToken cancellationToken)
    {
        var context = new ScanEventContext(
            attempt.Input.Workflow!,
            attempt.Input.Operation ?? "commit",
            attempt.StartedAt,
            attempt.Data.Step,
            attempt.Input.DeviceUid,
            attempt.Data.WarehouseId,
            attempt.Uuid,
            attempt.ScannedAt);
        return recorder.RecordAsync(context, attempt.Data.Scan ?? string.Empty, feedback, decoded: null, resolvedType: null, cancellationToken);
    }

    private async Task<ScanSubmitResultDto> RefusedAsync(Attempt attempt, DomainException refusal, bool offline, CancellationToken cancellationToken)
    {
        var (code, message, verdict) = await DescribeAsync(refusal, cancellationToken).ConfigureAwait(false);
        var outcome = await writer.OutcomeAsync(verdict, cancellationToken).ConfigureAwait(false);
        var conflict = new ScanConflictDto(code, message);
        if (offline && await ResolveByPolicyAsync(attempt, code, message, outcome, cancellationToken).ConfigureAwait(false) is { } resolved)
        {
            return resolved;
        }

        await RecordAsync(attempt, outcome.Feedback, cancellationToken).ConfigureAwait(false);
        if (offline)
        {
            var log = await NewLogAsync(attempt, cancellationToken).ConfigureAwait(false);
            log.Refuse(code, Cut(message), JsonSerializer.Serialize(outcome, Json));
            await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result(attempt, WmsScanSyncStatuses.Conflict, outcome, conflict, resolution: null);
    }

    private async Task<(string Code, string Message, ScanVerdict Verdict)> DescribeAsync(DomainException refusal, CancellationToken cancellationToken)
    {
        if (refusal is ScanRefusedException scan)
        {
            var feedback = await writer.WriteAsync(scan.Verdict, cancellationToken).ConfigureAwait(false);
            return (scan.Verdict.Code, feedback.Message, scan.Verdict);
        }

        var (code, message) = refusal switch
        {
            EntityNotFoundException => ("record_missing", refusal.Message),
            RequestValidationException invalid => ("rule_violation", invalid.Errors.Values.SelectMany(v => v).FirstOrDefault() ?? invalid.Message),
            _ => (refusal.Code, refusal.Message),
        };
        var verdict = new ScanVerdict(WmsScanSignals.Error, "rule_violation", Parameters: ScanValues.Of(("reason", message)));
        return (code, message, verdict);
    }

    private async Task<WmsScanSyncLog?> NewerWriteAsync(Attempt attempt, CancellationToken cancellationToken)
    {
        var key = ScanSubjectKey.For(attempt.Input.Workflow!, attempt.Data);
        if (key is null)
        {
            return null;
        }

        var uid = attempt.Input.DeviceUid;
        var at = attempt.ScannedAt;
        var applied = new List<string> { WmsScanSyncStatuses.Processed, WmsScanSyncStatuses.Resolved };
        var newer = await logs.ListAsync(
            l => l.SubjectKey == key && l.DeviceUid != uid && applied.Contains(l.Status) && l.ScannedAt > at,
            cancellationToken).ConfigureAwait(false);
        return newer.OrderByDescending(l => l.ScannedAt).FirstOrDefault();
    }

    private async Task EnsureNotStaleAsync(Attempt attempt, CancellationToken cancellationToken)
    {
        var replaces = string.Equals(attempt.Data.Mode, "set", StringComparison.Ordinal) || (attempt.Data.Mode is null && attempt.Data.Quantity is not null);
        if (!replaces || !string.Equals(attempt.Input.Workflow, WmsScanWorkflows.InventoryCount, StringComparison.Ordinal))
        {
            return;
        }

        var policy = await policies.ForDeviceAsync(attempt.Input.DeviceUid, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(policy, WmsScanConflictPolicies.Manual, StringComparison.Ordinal)
            && await NewerWriteAsync(attempt, cancellationToken).ConfigureAwait(false) is { } newer)
        {
            throw ScanRefusedException.Because(
                "stale_count",
                ScanValues.Of(("device", newer.DeviceUid), ("at", newer.ScannedAt.ToString("O", CultureInfo.InvariantCulture))));
        }
    }

    private async Task<string> NoteAsync(string key, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancellationToken) =>
        Cut(await translator.TranslateAsync("wms.sync." + key, parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key);

    private async Task<ScanSubmitResultDto?> ResolveByPolicyAsync(Attempt attempt, string code, string message, ScanOutcomeDto refusal, CancellationToken cancellationToken)
    {
        var policy = await policies.ForDeviceAsync(attempt.Input.DeviceUid, cancellationToken).ConfigureAwait(false);
        switch (policy)
        {
            case WmsScanConflictPolicies.ServerWins:
                var note = await NoteAsync("server_wins", ScanValues.Of(("code", code)), cancellationToken).ConfigureAwait(false);
                return await DiscardAsync(attempt, policy, note, code, message, refusal, cancellationToken).ConfigureAwait(false);
            case WmsScanConflictPolicies.LastWriteWins:
                if (await NewerWriteAsync(attempt, cancellationToken).ConfigureAwait(false) is { } newer)
                {
                    var superseded = await NoteAsync(
                        "last_write_wins_superseded",
                        ScanValues.Of(("uuid", newer.ClientEventUuid), ("at", newer.ScannedAt.ToString("O", CultureInfo.InvariantCulture))),
                        cancellationToken).ConfigureAwait(false);
                    return await DiscardAsync(attempt, policy, superseded, code, message, refusal, cancellationToken).ConfigureAwait(false);
                }

                var overridden = attempt.Data with { AllowOverride = true, AllowOverReceipt = true };
                return await ReapplyAsync(attempt, overridden, policy, "last_write_wins_applied", code, message, cancellationToken).ConfigureAwait(false);
            case WmsScanConflictPolicies.MergeQuantities when string.Equals(attempt.Input.Workflow, WmsScanWorkflows.InventoryCount, StringComparison.Ordinal):
                return await ReapplyAsync(attempt, attempt.Data with { Mode = "add" }, policy, "merge_quantities_applied", code, message, cancellationToken).ConfigureAwait(false);
            default:
                return null;
        }
    }

    private async Task<ScanSubmitResultDto> DiscardAsync(
        Attempt attempt,
        string policy,
        string note,
        string code,
        string message,
        ScanOutcomeDto refusal,
        CancellationToken cancellationToken)
    {
        var log = await NewLogAsync(attempt, cancellationToken).ConfigureAwait(false);
        log.Refuse(code, Cut(message), JsonSerializer.Serialize(refusal, Json));
        log.AutoResolve(policy, WmsScanSyncStatuses.Discarded, note, clock.UtcNow);
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        await RecordAsync(attempt, refusal.Feedback, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result(attempt, WmsScanSyncStatuses.Discarded, refusal, conflict: null, new ScanAutoResolutionDto(policy, note, code));
    }

    private async Task<ScanSubmitResultDto?> ReapplyAsync(
        Attempt attempt,
        ScanFlowData data,
        string policy,
        string noteKey,
        string code,
        string message,
        CancellationToken cancellationToken)
    {
        var note = await NoteAsync(noteKey, ScanValues.Of(), cancellationToken).ConfigureAwait(false);
        try
        {
            var outcome = await ApplyAsync(
                attempt,
                data,
                (log, json) =>
                {
                    log.Refuse(code, Cut(message), json);
                    log.AutoResolve(policy, WmsScanSyncStatuses.Resolved, note, clock.UtcNow);
                },
                cancellationToken).ConfigureAwait(false);
            await RecordAsync(attempt, outcome.Feedback, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Result(attempt, WmsScanSyncStatuses.Resolved, outcome, conflict: null, new ScanAutoResolutionDto(policy, note, code));
        }
        catch (DomainException)
        {
            unitOfWork.DiscardChanges();
            return null;
        }
    }

    private sealed record Attempt(ScanEventInput Input, ScanFlowData Data, DateTime ScannedAt, long StartedAt)
    {
        public string Uuid => Input.ClientEventUuid!;

        public long Sequence => Input.SequenceNumber ?? 0;
    }
}
