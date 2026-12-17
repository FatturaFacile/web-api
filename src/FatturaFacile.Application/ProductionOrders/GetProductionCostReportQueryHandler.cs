// <copyright file="GetProductionCostReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="GetProductionCostReportQuery"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="movements">The material movements.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class GetProductionCostReportQueryHandler(
    ProductionOrderStore store,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<ProductionOperationConfirmation> confirmations,
    AccountingCurrency currency) : IRequestHandler<GetProductionCostReportQuery, ProductionCostReportDto>
{
    /// <inheritdoc/>
    public Task<ProductionCostReportDto> Handle(GetProductionCostReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsClosed(ManufacturingProductionOrder order) => string.Equals(order.Status, ManufacturingProductionOrder.Closed, StringComparison.Ordinal);

    private static CostElementDto Element(ManufacturingProductionOrder order, decimal unit, decimal actual, decimal settled)
    {
        var forOutput = ProductionAmounts.Money(unit * order.CompletedQuantity);
        var variance = IsClosed(order) ? settled : actual - forOutput;
        return new CostElementDto(unit, ProductionAmounts.Money(unit * order.TargetQuantity), forOutput, ProductionAmounts.Money(actual), ProductionAmounts.Money(variance));
    }

    private static CostTotalsDto Totals(ManufacturingProductionOrder order, CostElementsDto elements)
    {
        CostElementDto[] all = [elements.Material, elements.Labor, elements.Overhead, elements.Subcontract];
        return new CostTotalsDto(
            all.Sum(e => e.StandardForTarget),
            all.Sum(e => e.StandardForOutput),
            all.Sum(e => e.Actual),
            ProductionAmounts.Money(order.ReceivedValue),
            IsClosed(order) ? 0m : ProductionAmounts.Money(order.WipBalance),
            all.Sum(e => e.Variance));
    }

    private async Task<ProductionCostReportDto> HandleCoreAsync(GetProductionCostReportQuery request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = order.Id;
        var moved = await movements.ListAsync(m => m.ProductionOrderId == id && m.JournalEntryId != null, cancellationToken).ConfigureAwait(false);
        var confirmed = await confirmations.ListAsync(c => c.ProductionOrderId == id && c.JournalEntryId != null, cancellationToken).ConfigureAwait(false);
        var elements = new CostElementsDto(
            Element(order, order.StdUnitMaterialCost, order.ActualMaterialCost, order.MaterialVariance),
            Element(order, order.StdUnitLaborCost, order.ActualLaborCost, order.LaborVariance),
            Element(order, order.StdUnitOverheadCost, order.ActualOverheadCost, order.OverheadVariance),
            Element(order, order.StdUnitSubcontractCost, order.ActualSubcontractCost, order.SubcontractVariance));
        Guid?[] settlement = [order.VarianceJournalEntryId];
        return new ProductionCostReportDto
        {
            ProductionOrderId = id,
            Status = order.Status,
            Currency = await currency.CodeAsync(cancellationToken).ConfigureAwait(false),
            TargetQuantity = order.TargetQuantity,
            ReceivedQuantity = order.CompletedQuantity,
            ScrappedQuantity = order.ScrappedQuantity,
            StandardUnitCost = order.StandardUnitCost,
            Elements = elements,
            Totals = Totals(order, elements),
            JournalEntryIds = [.. moved.Select(m => m.JournalEntryId).Concat(confirmed.Select(c => c.JournalEntryId)).Concat(settlement).OfType<Guid>().Distinct()],
            IsClosed = IsClosed(order),
        };
    }
}
