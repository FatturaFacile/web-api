// <copyright file="ConfirmOperationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ConfirmOperationCommand"/>: absorbs labour and overhead and backflushes the components.</summary>
/// <param name="store">The orders.</param>
/// <param name="operations">The operations.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="consumer">The consumption.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmOperationCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    ProductionMaterialConsumer consumer,
    ProductionLedger ledger,
    IMapper mapper,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmOperationCommand, ConfirmationOutcomeDto>
{
    /// <inheritdoc/>
    public Task<ConfirmationOutcomeDto> Handle(ConfirmOperationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(ManufacturingProductionOrder order, ProductionOrderOperation operation, ProductionOperationConfirmation confirmation)
    {
        operation.ActualSetupMinutes += confirmation.SetupMinutes;
        operation.ActualRunMinutes += confirmation.RunMinutes;
        operation.ActualLaborMinutes += confirmation.LaborMinutes;
        operation.ActualLaborCost += confirmation.LaborCost;
        operation.ActualOverheadCost += confirmation.OverheadCost;
        operation.CompletedQuantity += confirmation.GoodQuantity;
        operation.ScrappedQuantity += confirmation.ScrapQuantity;
        operation.Status = confirmation.IsFinal ? ProductionOrderOperation.Done : ProductionOrderOperation.Running;
        operation.StartedAt ??= confirmation.ConfirmedAt;
        operation.CompletedAt = confirmation.IsFinal ? confirmation.ConfirmedAt : null;
        order.ActualLaborCost += confirmation.LaborCost;
        order.ActualOverheadCost += confirmation.OverheadCost;
        order.ScrappedQuantity += confirmation.ScrapQuantity;
    }

    private async Task<ConfirmationOutcomeDto> HandleCoreAsync(ConfirmOperationCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var operation = await operations.GetByIdAsync(request.OperationId, cancellationToken).ConfigureAwait(false);
        if (operation is null || operation.ProductionOrderId != order.Id)
        {
            throw ProductionOrderErrors.OperationNotFound();
        }

        if (await ReplayAsync(request.OperationPostingUuid.Value, operation.Id, cancellationToken).ConfigureAwait(false) is { } earlier)
        {
            return new ConfirmationOutcomeDto(mapper.Map<OperationConfirmationDto>(earlier), Created: false);
        }

        if (operation.IsSubcontracted)
        {
            throw ProductionOrderErrors.Subcontracted();
        }

        if (string.Equals(operation.Status, ProductionOrderOperation.Done, StringComparison.Ordinal))
        {
            throw ProductionOrderErrors.OperationCompleted(operation.Sequence);
        }

        var confirmation = Confirmation(request, order, operation);
        await ledger.EnsureOpenAsync(confirmation.PostingDate, cancellationToken).ConfigureAwait(false);
        confirmation.JournalEntryId = await ledger.PostConversionAsync(order, confirmation, cancellationToken).ConfigureAwait(false);
        await confirmations.AddAsync(confirmation, cancellationToken).ConfigureAwait(false);
        Apply(order, operation, confirmation);
        operations.Update(operation);
        store.Touch(order);

        var processed = confirmation.GoodQuantity + confirmation.ScrapQuantity;
        if (processed > 0m)
        {
            await consumer.BackflushAsync(order, processed, l => l.OperationSequence == operation.Sequence, confirmation.PostingDate, cancellationToken).ConfigureAwait(false);
        }

        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ConfirmationOutcomeDto(mapper.Map<OperationConfirmationDto>(confirmation), Created: true);
    }

    private async Task<ProductionOperationConfirmation?> ReplayAsync(Guid? postingUuid, Guid operationId, CancellationToken cancellationToken)
    {
        if (postingUuid is null)
        {
            return null;
        }

        var found = await confirmations.ListAsync(c => c.PostingUuid == postingUuid, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 || found[0].ProductionOrderOperationId == operationId
            ? found.FirstOrDefault()
            : throw ProductionOrderErrors.PostingUuidReused();
    }

    private ProductionOperationConfirmation Confirmation(ConfirmOperationCommand request, ManufacturingProductionOrder order, ProductionOrderOperation operation)
    {
        var setup = ProductionAmounts.Money(request.SetupMinutes.Value ?? 0m);
        var run = ProductionAmounts.Money(request.RunMinutes.Value ?? 0m);
        var labor = ProductionAmounts.Money(request.LaborMinutes.Value ?? (setup + run));
        var good = ProductionAmounts.Quantity(request.GoodQuantity.Value ?? 0m);
        var scrap = ProductionAmounts.Quantity(request.ScrapQuantity.Value ?? 0m);
        var isFinal = request.IsFinal.Value == true;
        return good + scrap <= 0m && setup + run <= 0m && !isFinal
            ? throw ProductionOrderErrors.EmptyConfirmation()
            : new ProductionOperationConfirmation
            {
                ConfirmationNumber = ProductionAmounts.Number("CNF", clock.UtcNow),
                ProductionOrderId = order.Id,
                ProductionOrderOperationId = operation.Id,
                PostingUuid = request.OperationPostingUuid.Value,
                SetupMinutes = setup,
                RunMinutes = run,
                LaborMinutes = labor,
                DowntimeMinutes = ProductionAmounts.Money(request.DowntimeMinutes.Value ?? 0m),
                GoodQuantity = good,
                ScrapQuantity = scrap,
                ScrapReason = request.ScrapReason.Value,
                IsFinal = isFinal,
                LaborCost = ProductionAmounts.Money(labor / 60m * operation.LaborRate),
                OverheadCost = ProductionAmounts.Money((setup + run) / 60m * operation.OverheadRate),
                PostingDate = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
                ConfirmedBy = currentUser.UserId,
                ConfirmedAt = clock.UtcNow,
            };
    }
}
