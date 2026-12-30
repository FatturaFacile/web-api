// <copyright file="VatDepotRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Progressive numbering and stock balance of the Art. 50-bis load and unload register.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="entries">The register.</param>
/// <param name="executor">The query executor.</param>
public sealed class VatDepotRegister(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<VatDepotRegisterEntry> entries,
    IQueryExecutor executor)
{
    /// <summary>Gets the IVA warehouse the movement goes to; its revision serializes the progressive numbers.</summary>
    /// <param name="authorizationId">The authorization.</param>
    /// <param name="date">The date of the movement.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The warehouse.</returns>
    /// <exception cref="RequestValidationException">The authorization does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">It is not a usable IVA warehouse.</exception>
    public async Task<CustomsWarehouseAuthorization> OpenAsync(Guid authorizationId, DateOnly date, CancellationToken cancellationToken)
    {
        var authorization = await authorizations.GetByIdAsync(authorizationId, cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.UnknownReference("authorization_id");
        if (!string.Equals(authorization.RegimeType, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.RegimeNotVatDepot();
        }

        if (!authorization.IsUsableOn(date))
        {
            throw BondedWarehouseErrors.AuthorizationInactive(authorization.AuthorizationCode);
        }

        authorization.Revision++;
        return authorization;
    }

    /// <summary>Gets the next progressive number of a warehouse.</summary>
    /// <param name="authorizationId">The authorization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The number.</returns>
    public async Task<int> NextProgressiveAsync(Guid authorizationId, CancellationToken cancellationToken)
    {
        var last = await executor.ToListAsync(
            entries.Query().Where(e => e.AuthorizationId == authorizationId).OrderByDescending(e => e.RegisterProgressiveNumber).Take(1),
            cancellationToken).ConfigureAwait(false);
        return last.Count == 0 ? 1 : last[0].RegisterProgressiveNumber + 1;
    }

    /// <summary>Gets the quantity of a product and lot held according to the register: loads minus extractions.</summary>
    /// <param name="authorizationId">The authorization.</param>
    /// <param name="productId">The product.</param>
    /// <param name="lotReference">The lot reference.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The balance.</returns>
    public async Task<decimal> BalanceAsync(Guid authorizationId, Guid productId, string? lotReference, CancellationToken cancellationToken)
    {
        var rows = await entries.ListAsync(
            e => e.AuthorizationId == authorizationId && e.ProductId == productId && e.LotReference == lotReference,
            cancellationToken).ConfigureAwait(false);
        return rows.Sum(e => IsExtraction(e.MovementType) ? -e.Quantity : e.Quantity);
    }

    private static bool IsExtraction(string movementType) =>
        !string.Equals(VatDepotCalculator.DocumentTypeOf(movementType), BondedWarehouseVocabulary.SdiNone, StringComparison.Ordinal);
}
