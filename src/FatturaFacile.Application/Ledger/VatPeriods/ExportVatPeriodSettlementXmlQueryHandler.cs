// <copyright file="ExportVatPeriodSettlementXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Handles <see cref="ExportVatPeriodSettlementXmlQuery"/>: needs accounting access (Laravel policy "viewAny").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="periods">The period settlement repository.</param>
public sealed class ExportVatPeriodSettlementXmlQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlementPeriod> periods)
    : IRequestHandler<ExportVatPeriodSettlementXmlQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportVatPeriodSettlementXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportVatPeriodSettlementXmlQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var period = await periods.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw VatPeriodSettlementErrors.Missing();
        return VatPeriodSettlementDocuments.Xml(period);
    }
}
