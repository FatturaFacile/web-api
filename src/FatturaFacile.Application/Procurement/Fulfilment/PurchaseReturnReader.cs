// <copyright file="PurchaseReturnReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Finds the purchase returns of the tenant and presents them with their lines.
/// </summary>
/// <param name="returns">The purchase returns.</param>
/// <param name="lines">The lines of the purchase returns.</param>
public sealed class PurchaseReturnReader(IRepository<PurchaseReturn> returns, IRepository<PurchaseReturnLine> lines)
{
    /// <summary>
    /// Orders the lines of a return the way they were written.
    /// </summary>
    /// <param name="rows">The lines.</param>
    /// <returns>The ordered lines.</returns>
    public static IReadOnlyList<PurchaseReturnLine> Ordered(IEnumerable<PurchaseReturnLine> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)];
    }

    /// <summary>
    /// Gets a return of the tenant.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked return.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The return does not exist (404).</exception>
    public Task<PurchaseReturn> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Presents a return with its lines.
    /// </summary>
    /// <param name="purchaseReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<PurchaseReturnDto> PresentAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(purchaseReturn);
        return PresentCoreAsync(purchaseReturn, cancellationToken);
    }

    /// <summary>
    /// Loads the lines of several returns at once.
    /// </summary>
    /// <param name="returnIds">The returns.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ordered lines of each return that has some.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseReturnLine>>> LinesOfAsync(IReadOnlyCollection<Guid> returnIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(returnIds);
        return LinesOfCoreAsync([.. returnIds], cancellationToken);
    }

    private async Task<PurchaseReturn> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.PurchaseReturnMissing();

    private async Task<PurchaseReturnDto> PresentCoreAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.PurchaseReturnId == purchaseReturn.Id, cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReturn(purchaseReturn, Ordered(rows));
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseReturnLine>>> LinesOfCoreAsync(Guid[] returnIds, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => returnIds.Contains(l.PurchaseReturnId), cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(l => l.PurchaseReturnId).ToDictionary(g => g.Key, Ordered);
    }
}
