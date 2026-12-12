// <copyright file="ReopenedReceivables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The receivables that open again when a covering effect comes back (Laravel "ScheduleCoverage"). The changes are not saved here.
/// </summary>
/// <param name="installments">The reopened installments.</param>
/// <param name="allocations">The allocations of the effects.</param>
public sealed class ReopenedReceivables(IRepository<ReopenedInstallment> installments, IRepository<EffectAllocation> allocations)
{
    /// <summary>Gets the allocations of an effect that cover receivables, history included.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations, oldest first.</returns>
    public async Task<IReadOnlyList<EffectAllocation>> AllocationsAsync(Guid effectId, CancellationToken cancellationToken)
    {
        var rows = await allocations.ListAsync(a => a.PortfolioEffectId == effectId && a.Kind == PortfolioAllocationKinds.CoversReceivable, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)];
    }

    /// <summary>
    /// Reopens one overdue receivable per covered installment. The first one also carries the part of the nominal not tied to an
    /// installment and the charged costs.
    /// </summary>
    /// <param name="effect">The effect.</param>
    /// <param name="date">The new due date.</param>
    /// <param name="charges">The charged costs.</param>
    /// <param name="at">When the allocations are undone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened installments.</returns>
    public Task<IReadOnlyList<Guid>> ReopenAsync(PortfolioEffect effect, DateOnly date, decimal charges, DateTime at, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return ReopenCoreAsync(effect, date, charges, at, cancellationToken);
    }

    /// <summary>Adds costs charged later to the first reopened installment.</summary>
    /// <param name="ids">The reopened installments.</param>
    /// <param name="charges">The costs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the costs are added.</returns>
    public Task AddChargesAsync(IReadOnlyList<Guid> ids, decimal charges, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return AddChargesCoreAsync(ids, charges, cancellationToken);
    }

    /// <summary>Closes the reopened receivables.</summary>
    /// <param name="ids">The reopened installments.</param>
    /// <param name="status">Why they close.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when they are closed.</returns>
    public Task CloseAsync(IReadOnlyList<Guid> ids, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return CloseCoreAsync(ids, status, cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> ReopenCoreAsync(PortfolioEffect effect, DateOnly date, decimal charges, DateTime at, CancellationToken cancellationToken)
    {
        var rows = (await AllocationsAsync(effect.Id, cancellationToken).ConfigureAwait(false)).Where(a => a.ReversedAt is null).ToList();
        if (rows.Count == 0 || effect.CustomerId is not { } customer)
        {
            return [];
        }

        var extra = charges + effect.Amount - rows.Sum(a => a.Amount);
        List<Guid> ids = [];
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var reopened = new ReopenedInstallment(row.InvoiceInstallmentId!.Value, row.InvoiceId!.Value, customer, date, index == 0 ? row.Amount + extra : row.Amount);
            await installments.AddAsync(reopened, cancellationToken).ConfigureAwait(false);
            row.Reverse(at);
            allocations.Update(row);
            ids.Add(reopened.Id);
        }

        return ids;
    }

    private async Task AddChargesCoreAsync(IReadOnlyList<Guid> ids, decimal charges, CancellationToken cancellationToken)
    {
        if (ids.Count == 0 || charges <= 0m)
        {
            return;
        }

        if (await installments.GetByIdAsync(ids[0], cancellationToken).ConfigureAwait(false) is { } first)
        {
            first.AddCharges(charges);
            installments.Update(first);
        }
    }

    private async Task CloseCoreAsync(IReadOnlyList<Guid> ids, string status, CancellationToken cancellationToken)
    {
        foreach (var id in ids)
        {
            if (await installments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } row)
            {
                row.Close(status);
                installments.Update(row);
            }
        }
    }
}
