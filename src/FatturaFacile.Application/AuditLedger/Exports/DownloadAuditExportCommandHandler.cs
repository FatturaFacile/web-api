// <copyright file="DownloadAuditExportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Handles <see cref="DownloadAuditExportCommand"/>: reads the package of a completed export, writes an
/// "AUDIT_EXPORT_DOWNLOADED" entry to the ledger and returns the package with its hash and signature.
/// </summary>
/// <param name="finder">The finder of exports.</param>
/// <param name="store">The package store.</param>
/// <param name="ledger">The audit ledger.</param>
public sealed class DownloadAuditExportCommandHandler(AuditExportFinder finder, IAuditPackageStore store, IAuditLedger ledger)
    : IRequestHandler<DownloadAuditExportCommand, AuditExportDownload>
{
    /// <inheritdoc/>
    public Task<AuditExportDownload> Handle(DownloadAuditExportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditExportDownload> HandleCoreAsync(DownloadAuditExportCommand request, CancellationToken cancellationToken)
    {
        var export = await finder.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (export is null || !string.Equals(export.Status, AuditExport.StatusCompleted, StringComparison.Ordinal) || export.Path is null)
        {
            throw AuditLedgerErrors.Unavailable();
        }

        var content = await store.ReadAsync(export.Path, cancellationToken).ConfigureAwait(false) ?? throw AuditLedgerErrors.Missing();
        await ledger.AppendAsync(
            new AppendAuditEntry(
                AuditLedgerModule.LedgerModuleCode,
                "AUDIT_EXPORT_DOWNLOADED",
                "AuditExport",
                export.Id.ToString("D"),
                After: new Dictionary<string, object?>(StringComparer.Ordinal) { ["sha256"] = export.Sha256 },
                Category: AuditCategories.Access),
            cancellationToken).ConfigureAwait(false);
        return new AuditExportDownload(
            content,
            $"audit-ledger-{AuditExportFinder.Day(export.FromDate)}-{AuditExportFinder.Day(export.ToDate)}.zip",
            export.Sha256 ?? string.Empty,
            export.Signature ?? string.Empty);
    }
}
