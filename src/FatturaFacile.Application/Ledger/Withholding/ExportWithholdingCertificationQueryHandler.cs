// <copyright file="ExportWithholdingCertificationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="ExportWithholdingCertificationQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="lines">The settlement line repository.</param>
public sealed class ExportWithholdingCertificationQueryHandler(LedgerAccountingAccess access, IRepository<WithholdingSettlement> settlements, IRepository<WithholdingSettlementLine> lines)
    : IRequestHandler<ExportWithholdingCertificationQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportWithholdingCertificationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportWithholdingCertificationQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year.GetValueOrDefault();
        var ids = (await settlements.ListAsync(s => s.Year == year, cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.WithholdingSettlementId), cancellationToken).ConfigureAwait(false);
        return WithholdingCertificationCsvWriter.Write(year, rows);
    }
}
