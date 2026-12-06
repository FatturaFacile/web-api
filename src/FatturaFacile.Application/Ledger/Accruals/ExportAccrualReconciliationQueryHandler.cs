// <copyright file="ExportAccrualReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="ExportAccrualReconciliationQuery"/>.
/// </summary>
/// <param name="exporter">The reconciliation exporter.</param>
public sealed class ExportAccrualReconciliationQueryHandler(AccrualReconciliationExporter exporter) : IRequestHandler<ExportAccrualReconciliationQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportAccrualReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return exporter.ExportAsync(request, request.Format ?? AccrualReconciliationExporter.Csv, cancellationToken);
    }
}
