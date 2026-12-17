// <copyright file="ProductionConfirmationRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Posts an operation confirmation: conversion costs, operation actuals and backflush. The caller saves the order.</summary>
/// <param name="store">The store.</param>
/// <param name="operations">The operations.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="consumer">The consumer.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="inspections">The production inspections.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ProductionConfirmationRecorder(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    ProductionMaterialConsumer consumer,
    ProductionLedger ledger,
    ProductionInspections inspections,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Records a confirmation of an operation.</summary>
    /// <param name="order">The open order.</param>
    /// <param name="operation">The operation of the order.</param>
    /// <param name="input">The times and quantities.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    public Task<ProductionOperationConfirmation> RecordAsync(ManufacturingProductionOrder order, ProductionOrderOperation operation, ProductionConfirmationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(input);
        return RecordCoreAsync(order, operation, input, cancellationToken);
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

    private async Task<ProductionOperationConfirmation> RecordCoreAsync(ManufacturingProductionOrder order, ProductionOrderOperation operation, ProductionConfirmationInput input, CancellationToken cancellationToken)
    {
        if (operation.IsSubcontracted)
        {
            throw ProductionOrderErrors.Subcontracted();
        }

        if (string.Equals(operation.Status, ProductionOrderOperation.Done, StringComparison.Ordinal))
        {
            throw ProductionOrderErrors.OperationCompleted(operation.Sequence);
        }

        var confirmation = Build(order, operation, input);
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

        await inspections.OnOperationAsync(order, operation.Id, confirmation.GoodQuantity, cancellationToken).ConfigureAwait(false);
        return confirmation;
    }

    private ProductionOperationConfirmation Build(ManufacturingProductionOrder order, ProductionOrderOperation operation, ProductionConfirmationInput input)
    {
        var setup = ProductionAmounts.Money(input.SetupMinutes);
        var run = ProductionAmounts.Money(input.RunMinutes);
        var labor = ProductionAmounts.Money(input.LaborMinutes ?? (setup + run));
        var good = ProductionAmounts.Quantity(input.GoodQuantity);
        var scrap = ProductionAmounts.Quantity(input.ScrapQuantity);
        return good + scrap <= 0m && setup + run <= 0m && !input.IsFinal
            ? throw ProductionOrderErrors.EmptyConfirmation()
            : new ProductionOperationConfirmation
            {
                ConfirmationNumber = ProductionAmounts.Number("CNF", clock.UtcNow),
                ProductionOrderId = order.Id,
                ProductionOrderOperationId = operation.Id,
                PostingUuid = input.PostingUuid,
                SetupMinutes = setup,
                RunMinutes = run,
                LaborMinutes = labor,
                DowntimeMinutes = ProductionAmounts.Money(input.DowntimeMinutes),
                GoodQuantity = good,
                ScrapQuantity = scrap,
                ScrapReason = input.ScrapReason,
                IsFinal = input.IsFinal,
                LaborCost = ProductionAmounts.Money(labor / 60m * operation.LaborRate),
                OverheadCost = ProductionAmounts.Money((setup + run) / 60m * operation.OverheadRate),
                PostingDate = input.PostingDate ?? DateOnly.FromDateTime(clock.UtcNow),
                ConfirmedBy = currentUser.UserId,
                ConfirmedAt = clock.UtcNow,
            };
    }
}
