// <copyright file="ExportAuditTrailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// Handles <see cref="ExportAuditTrailQuery"/>.
/// </summary>
/// <param name="reader">The audit trail reader.</param>
public sealed class ExportAuditTrailQueryHandler(AuditTrailReader reader) : IRequestHandler<ExportAuditTrailQuery, AuditTrailExportResult>
{
    /// <inheritdoc/>
    public Task<AuditTrailExportResult> Handle(ExportAuditTrailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditTrailExportResult> HandleCoreAsync(ExportAuditTrailQuery query, CancellationToken cancellationToken)
    {
        var from = query.From!.Value;
        var to = query.To!.Value;
        var rows = await reader.RowsAsync(from, to, cancellationToken).ConfigureAwait(false);
        return string.Equals(query.Format, ExportAuditTrailQuery.Json, StringComparison.Ordinal)
            ? new AuditTrailExportResult(rows, File: null)
            : new AuditTrailExportResult(rows, AuditTrailCsvWriter.Write(rows, from, to));
    }
}
