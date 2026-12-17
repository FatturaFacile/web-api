// <copyright file="PostOrderEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="PostOrderEntryCommand"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="source">The production orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PostOrderEntryCommandHandler(CostLedgerService ledgers, IProductionOrderSource source, TimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<PostOrderEntryCommand, LedgerEntryDto?>
{
    /// <inheritdoc/>
    public Task<LedgerEntryDto?> Handle(PostOrderEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerEntryDto?> HandleCoreAsync(PostOrderEntryCommand request, CancellationToken cancellationToken)
    {
        var order = await ledgers.OrderAsync(request.OrderId, cancellationToken).ConfigureAwait(false);
        var amount = LedgerContract.Amount(request.Amount.Value!.Value);
        if (amount == 0m)
        {
            return null;
        }

        if (!order.IsOpen)
        {
            throw CostingErrors.OrderNotOpen(order.Status);
        }

        var ledger = await ledgers.EnsureAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(ledger.Status, LedgerContract.SettledClosed, StringComparison.Ordinal))
        {
            throw CostingErrors.LedgerSettled();
        }

        var type = request.EntryType.Value!;
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var description = request.Description.Value ?? $"{type}: {order.Number}";
        var quantity = request.Quantity.Value ?? 0m;
        var journal = ledger.PostToGl
            ? await source.PostWipAsync(new(order.Id, type, amount, quantity, request.MfgItemId.Value, date, description), cancellationToken).ConfigureAwait(false)
            : null;
        var entry = await ledgers.PostAsync(
            ledger,
            new(type, amount, quantity, request.Minutes.Value, date, request.MfgItemId.Value, request.WorkCenterId.Value, request.StandardRate.Value, description, journal),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LedgerEntryDto>(entry);
    }
}
