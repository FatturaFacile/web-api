// <copyright file="WmsScanSyncLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The ledger of the events a terminal submitted: the key of replays and the queue of conflicts.
/// </summary>
public sealed class WmsScanSyncLog : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the registered device.</summary>
    public Guid? DeviceId { get; init; }

    /// <summary>Gets the identifier of the device.</summary>
    public string DeviceUid { get; init; } = string.Empty;

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the client event.</summary>
    public string ClientEventUuid { get; init; } = string.Empty;

    /// <summary>Gets the position in the queue of the device.</summary>
    public long SequenceNumber { get; init; }

    /// <summary>Gets the flow.</summary>
    public string Workflow { get; init; } = string.Empty;

    /// <summary>Gets the operation.</summary>
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets what the event writes to.</summary>
    public string? SubjectKey { get; init; }

    /// <summary>Gets the submitted data as JSON.</summary>
    public string Payload { get; init; } = "{}";

    /// <summary>Gets when the code was scanned.</summary>
    public DateTime ScannedAt { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; } = WmsScanSyncStatuses.Processed;

    /// <summary>Gets the answer as JSON.</summary>
    public string? Result { get; private set; }

    /// <summary>Gets the code of the refusal.</summary>
    public string? ConflictCode { get; private set; }

    /// <summary>Gets the text of the refusal.</summary>
    public string? ConflictMessage { get; private set; }

    /// <summary>Gets when the event was applied.</summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <summary>Gets the supervisor who resolved the conflict.</summary>
    public Guid? ResolvedBy { get; private set; }

    /// <summary>Gets when the conflict was closed.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>Gets how the conflict was closed.</summary>
    public string? Resolution { get; private set; }

    /// <summary>Gets the note of the closing.</summary>
    public string? ResolutionNote { get; private set; }

    /// <summary>Gets the policy that closed the conflict.</summary>
    public string? AutoResolutionPolicy { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records that the event was applied.</summary>
    /// <param name="result">The answer as JSON.</param>
    /// <param name="at">The time.</param>
    public void Complete(string result, DateTime at)
    {
        Result = result;
        ProcessedAt = at;
    }

    /// <summary>Records that the event was refused.</summary>
    /// <param name="code">The code.</param>
    /// <param name="message">The text.</param>
    /// <param name="result">The answer as JSON.</param>
    public void Refuse(string code, string message, string result)
    {
        Status = WmsScanSyncStatuses.Conflict;
        ConflictCode = code;
        ConflictMessage = message;
        Result = result;
    }

    /// <summary>Closes a conflict with the decision of a supervisor.</summary>
    /// <param name="action">The decision.</param>
    /// <param name="status">The new status.</param>
    /// <param name="note">The note.</param>
    /// <param name="by">The supervisor.</param>
    /// <param name="at">The moment.</param>
    public void Decide(string action, string status, string? note, Guid? by, DateTime at)
    {
        Status = status;
        Resolution = action;
        ResolutionNote = note;
        ResolvedBy = by;
        ResolvedAt = at;
    }

    /// <summary>Records that a retry was refused again.</summary>
    /// <param name="code">The refusal code.</param>
    /// <param name="message">The refusal text.</param>
    public void StillRefused(string code, string message)
    {
        ConflictCode = code;
        ConflictMessage = message;
    }

    /// <summary>Records that a conflict policy closed a refused event.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="status">The resulting state.</param>
    /// <param name="note">The note.</param>
    /// <param name="at">The time.</param>
    public void AutoResolve(string policy, string status, string note, DateTime at)
    {
        AutoResolutionPolicy = policy;
        Status = status;
        Resolution = "auto";
        ResolutionNote = note;
        ResolvedAt = at;
        ProcessedAt = string.Equals(status, WmsScanSyncStatuses.Resolved, StringComparison.Ordinal) ? at : null;
    }
}
