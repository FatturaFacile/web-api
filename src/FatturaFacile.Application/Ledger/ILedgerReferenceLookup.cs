// <copyright file="ILedgerReferenceLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Looks up the records an account or a template posting can point to: the VAT codes (Laravel "exists:vat_codes,id"), the cost
/// centers (Laravel "tenantExists('cost_centers')") and the fiscal periods. The cost centers and the fiscal periods are real; the
/// VAT codes belong to a later slice and the infrastructure registers a stand-in until they are ported.
/// </summary>
public interface ILedgerReferenceLookup
{
    /// <summary>
    /// Determines whether a VAT code exists.
    /// </summary>
    /// <param name="vatCodeId">The VAT code identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the VAT code exists.</returns>
    public Task<bool> VatCodeExistsAsync(Guid vatCodeId, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a cost center exists for the active tenant.
    /// </summary>
    /// <param name="costCenterId">The cost center identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the cost center exists.</returns>
    public Task<bool> CostCenterExistsAsync(Guid costCenterId, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a fiscal period exists for the active tenant (Laravel "tenantExists('fiscal_periods')").
    /// </summary>
    /// <param name="fiscalPeriodId">The fiscal period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the fiscal period exists.</returns>
    public Task<bool> FiscalPeriodExistsAsync(Guid fiscalPeriodId, CancellationToken cancellationToken);

    /// <summary>
    /// Resolves the codes of VAT codes and cost centers.
    /// </summary>
    /// <param name="vatCodeIds">The VAT code identifiers.</param>
    /// <param name="costCenterIds">The cost center identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes of the records that were found.</returns>
    public Task<LedgerReferenceCodes> CodesAsync(IReadOnlyCollection<Guid> vatCodeIds, IReadOnlyCollection<Guid> costCenterIds, CancellationToken cancellationToken);
}
