// <copyright file="ExportTaxSettlementStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ExportTaxSettlementStatementQuery"/>: needs accounting access (Laravel policy "export").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
public sealed class ExportTaxSettlementStatementQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlement> settlements)
    : IRequestHandler<ExportTaxSettlementStatementQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportTaxSettlementStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportTaxSettlementStatementQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        return string.Equals(request.Format, ExportTaxSettlementStatementQuery.PdfFormat, StringComparison.Ordinal)
            ? SwissSettlementDocuments.Pdf(settlement)
            : SwissSettlementDocuments.Csv(settlement);
    }
}
