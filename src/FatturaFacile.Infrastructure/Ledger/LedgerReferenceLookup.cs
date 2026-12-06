// <copyright file="LedgerReferenceLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Infrastructure.Ledger;

/// <summary>
/// Looks up the records an account or a template posting can point to. The cost centers and the fiscal periods are real (they belong
/// to the active tenant and company, like every other repository read); the VAT codes are a stand-in until they are ported: every
/// non-empty identifier is accepted and no VAT code is resolved, so the "vat_code" field of an account stays empty.
/// </summary>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="fiscalPeriods">The fiscal period repository.</param>
public sealed class LedgerReferenceLookup(IRepository<CostCenter> costCenters, IRepository<FiscalPeriod> fiscalPeriods) : ILedgerReferenceLookup
{
    /// <inheritdoc/>
    public Task<bool> VatCodeExistsAsync(Guid vatCodeId, CancellationToken cancellationToken) => Task.FromResult(vatCodeId != Guid.Empty);

    /// <inheritdoc/>
    public Task<bool> CostCenterExistsAsync(Guid costCenterId, CancellationToken cancellationToken) =>
        costCenters.AnyAsync(c => c.Id == costCenterId, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> FiscalPeriodExistsAsync(Guid fiscalPeriodId, CancellationToken cancellationToken) =>
        fiscalPeriods.AnyAsync(p => p.Id == fiscalPeriodId, cancellationToken);

    /// <inheritdoc/>
    public Task<LedgerReferenceCodes> CodesAsync(IReadOnlyCollection<Guid> vatCodeIds, IReadOnlyCollection<Guid> costCenterIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(costCenterIds);
        return costCenterIds.Count == 0 ? Task.FromResult(LedgerReferenceCodes.Empty) : CostCenterCodesAsync(costCenterIds, cancellationToken);
    }

    private async Task<LedgerReferenceCodes> CostCenterCodesAsync(IReadOnlyCollection<Guid> costCenterIds, CancellationToken cancellationToken)
    {
        var found = await costCenters.ListAsync(c => costCenterIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return new LedgerReferenceCodes(LedgerReferenceCodes.Empty.VatCodes, found.ToDictionary(c => c.Id, c => c.Code));
    }
}
