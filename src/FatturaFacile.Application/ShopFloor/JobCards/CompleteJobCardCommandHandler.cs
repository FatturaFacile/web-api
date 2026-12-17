// <copyright file="CompleteJobCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Confirms the time from start to now, less downtime, with the good and scrapped units.</summary>
/// <param name="store">The store.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="operations">The operations.</param>
/// <param name="cards">The cards.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CompleteJobCardCommandHandler(
    ProductionOrderStore store,
    ProductionConfirmationRecorder recorder,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingJobCard> cards,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteJobCardCommand, JobCardDto>
{
    /// <inheritdoc/>
    public Task<JobCardDto> Handle(CompleteJobCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobCardDto> HandleCoreAsync(CompleteJobCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopFloorErrors.JobCardNotFound();
        var order = await store.RequireOpenAsync(card.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(card.Status, ManufacturingJobCard.Active, StringComparison.Ordinal))
        {
            throw ShopFloorErrors.JobCardStatus(card.ExecutionNumber, card.Status);
        }

        var operation = await operations.GetByIdAsync(card.ProductionOrderOperationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        var now = clock.UtcNow;
        var elapsed = (decimal)Math.Floor((now - card.StartedAt).TotalSeconds) / 60m;
        var setup = ProductionAmounts.Money(request.SetupMinutes.Value ?? 0m);
        var confirmation = await recorder.RecordAsync(
            order,
            operation,
            new ProductionConfirmationInput
            {
                SetupMinutes = setup,
                RunMinutes = Math.Max(0m, elapsed - card.DowntimeMinutes - setup),
                LaborMinutes = request.LaborMinutes.Value,
                DowntimeMinutes = card.DowntimeMinutes,
                GoodQuantity = request.GoodUnits.Value ?? 0m,
                ScrapQuantity = request.ScrapUnits.Value ?? 0m,
                ScrapReason = request.ScrapReason.Value,
                IsFinal = request.IsFinal.Value == true,
                PostingDate = request.PostingDate.Value,
            },
            cancellationToken).ConfigureAwait(false);
        store.Save(order);

        card.Status = ManufacturingJobCard.Completed;
        card.GoodUnits = confirmation.GoodQuantity;
        card.ScrapUnits = confirmation.ScrapQuantity;
        card.CompletedAt = now;
        card.ConfirmationId = confirmation.Id;
        cards.Update(card);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<JobCardDto>(card);
    }
}
