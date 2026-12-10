// <copyright file="AuditExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// An export package of the audit ledger.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="Status">"queued", "running", "completed" or "failed".</param>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
/// <param name="Filters">The filters of the export.</param>
/// <param name="EntriesCount">The number of exported entries.</param>
/// <param name="FromSequence">The first exported sequence.</param>
/// <param name="ToSequence">The last exported sequence.</param>
/// <param name="StartHash">The hash that precedes the first exported entry.</param>
/// <param name="EndHash">The hash of the last exported entry.</param>
/// <param name="VerificationOutcome">The outcome of the verification of the exported chain.</param>
/// <param name="Sha256">The SHA-256 of the package.</param>
/// <param name="Signature">The signature of the package.</param>
/// <param name="Error">"export_failed" when the export failed.</param>
/// <param name="CreatedAt">When it was requested (ISO 8601).</param>
/// <param name="CompletedAt">When it completed (ISO 8601).</param>
/// <param name="DownloadUrl">The path of the download, once completed.</param>
public sealed record AuditExportDto(
    Guid Id,
    string Status,
    string From,
    string To,
    IReadOnlyDictionary<string, string> Filters,
    long? EntriesCount,
    long? FromSequence,
    long? ToSequence,
    string? StartHash,
    string? EndHash,
    string? VerificationOutcome,
    string? Sha256,
    string? Signature,
    string? Error,
    string CreatedAt,
    string? CompletedAt,
    string? DownloadUrl);
