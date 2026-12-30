// <copyright file="AllocateReceivablesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Records the allocations of the request in one transaction (credit managers only).
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="items">The receivable item repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class AllocateReceivablesCommandHandler(
    CreditManagerGuard guard,
    ReceivableReconciler reconciler,
    ICurrentUserService currentUser,
    IRepository<ReceivableOpenItem> items,
    ITenantCalendar calendar)
    : IRequestHandler<AllocateReceivablesCommand, AllocationResultDto>
{
    /// <inheritdoc />
    public Task<AllocationResultDto> Handle(AllocateReceivablesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationResultDto> HandleCoreAsync(AllocateReceivablesCommand request, CancellationToken cancellationToken)
    {

        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        List<AllocationInput> inputs =
        [
            .. request.Allocations.Value!.Select(l => new AllocationInput(l.ReceivableItemId!.Value, l.Type!.Trim(), l.Amount!.Value, l.ValueDate!.Value, l.SourceId, l.Reference, l.Notes)),
        ];
        var allocations = await reconciler.AllocateManyAsync(inputs, currentUser.UserId, cancellationToken).ConfigureAwait(false);

        // The tracked instances carry the balances just recomputed, which are not in the database yet
        List<ReceivableOpenItem> touched = [];
        foreach (var id in inputs.Select(i => i.ReceivableItemId).Distinct())
        {
            touched.Add((await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))!);
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new AllocationResultDto(
            [.. allocations.Select(ReceivableProjection.ToDto)],
            [.. touched.ConvertAll(i => ReceivableProjection.ToDto(i, today, allocations: null))]);
    }
}
