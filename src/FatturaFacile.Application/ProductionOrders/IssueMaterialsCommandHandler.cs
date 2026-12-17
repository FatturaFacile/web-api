// <copyright file="IssueMaterialsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="IssueMaterialsCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="consumer">The consumption.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueMaterialsCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderLine> lines,
    ProductionMaterialConsumer consumer,
    ProductionLedger ledger,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueMaterialsCommand, IReadOnlyList<MaterialMovementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MaterialMovementDto>> Handle(IssueMaterialsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MaterialMovementDto>> HandleCoreAsync(IssueMaterialsCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var moved = new List<MaterialMovementDto>();
        foreach (var wanted in request.Lines.Value!)
        {
            var line = await lines.GetByIdAsync(wanted.LineId.Value!.Value, cancellationToken).ConfigureAwait(false);
            if (line is null || line.ProductionOrderId != order.Id)
            {
                throw ProductionOrderErrors.ForeignLine();
            }

            var quantity = ProductionAmounts.Quantity(wanted.Quantity.Value!.Value);
            if (request.AllowOverIssue.Value != true && quantity > line.OpenQuantity)
            {
                throw ProductionOrderErrors.OverIssue(line.OpenQuantity);
            }

            var movement = await consumer.ConsumeAsync(order, line, quantity, (ProductionMaterialMovement.Issue, date, wanted.LotId.Value), cancellationToken).ConfigureAwait(false);
            moved.Add(mapper.Map<MaterialMovementDto>(movement));
        }

        store.Touch(order);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return moved;
    }
}
