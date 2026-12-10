// <copyright file="AuditLedgerErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The refusals of the audit ledger. The codes are translation keys under "problems." (backend-driven localization).
/// </summary>
public static class AuditLedgerErrors
{
    /// <summary>The export does not exist.</summary>
    public const string ExportNotFound = "audit_export_not_found";

    /// <summary>The export has no package to download.</summary>
    public const string ExportUnavailable = "audit_export_unavailable";

    /// <summary>The package is no longer stored.</summary>
    public const string PackageMissing = "audit_export_package_missing";

    /// <summary>The member may not read the history of the record.</summary>
    public const string HistoryForbidden = "audit_history_forbidden";

    /// <summary>A verification of the chain is already running.</summary>
    public const string VerificationRunning = "audit_verification_running";

    /// <summary>
    /// Gets the refusal of an export that does not exist (or belongs to another tenant).
    /// </summary>
    /// <param name="id">The id of the export.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Export(string id) =>
        new(ExportNotFound, "The export does not exist.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = id });

    /// <summary>
    /// Gets the refusal of an export whose package cannot be downloaded (not completed, or without a package).
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Unavailable() =>
        new(ExportUnavailable, "The export is not available.", parameters: null);

    /// <summary>
    /// Gets the refusal of an export whose package is no longer stored.
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Missing() =>
        new(PackageMissing, "The export package is no longer stored.", parameters: null);

    /// <summary>
    /// Gets the refusal of a member who may not read the history of a type of record.
    /// </summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new(HistoryForbidden, "You are not allowed to view the history of this record.");

    /// <summary>
    /// Gets the refusal of a verification while another one is running.
    /// </summary>
    /// <param name="runId">The running verification.</param>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyRunning(Guid runId) =>
        new(VerificationRunning, $"An integrity verification is already running ({runId}).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["run_id"] = runId });
}
