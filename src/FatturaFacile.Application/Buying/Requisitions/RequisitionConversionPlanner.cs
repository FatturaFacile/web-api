// <copyright file="RequisitionConversionPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Checks a conversion request against the requisitions (Laravel "ConvertRequisitionsToProcurementHandler"): every line must
/// exist and belong to a requisition that can be converted, the quantity requested for a line (summed over the request) must
/// not exceed what is left to convert, and all the requisitions must share one currency.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lines">The requisition line repository.</param>
public sealed class RequisitionConversionPlanner(IRepository<PurchaseRequisition> requisitions, IRepository<PurchaseRequisitionLine> lines)
{
    private const string DefaultCurrency = "EUR";
    private const string ItemsField = "items";

    /// <summary>
    /// Builds the plan of a conversion.
    /// </summary>
    /// <param name="items">The lines and quantities requested.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checked plan.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line is unknown, not convertible or over-converted, or the currencies differ (422).</exception>
    public Task<ConversionPlan> PlanAsync(IReadOnlyList<ConversionItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return PlanCoreAsync(items, cancellationToken);
    }

    private static string Field(int index, string name) => ItemsField + "." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static decimal Round(decimal value) => decimal.Round(value, 4, MidpointRounding.AwayFromZero);

    private static PreparedConversionLine Prepare(PurchaseRequisition requisition, PurchaseRequisitionLine line, decimal quantity) =>
        new(
            requisition.Id,
            requisition.RequisitionNumber,
            line.Id,
            line.CatalogItemId,
            line.SupplierCatalogId,
            line.Description,
            quantity,
            line.UnitOfMeasure,
            line.EstimatedUnitPrice,
            line.CostCenterId ?? requisition.CostCenterId,
            line.ProjectId ?? requisition.ProjectId,
            requisition.RequestedDeliveryDate,
            [line.Id]);

    private async Task<ConversionPlan> PlanCoreAsync(IReadOnlyList<ConversionItem> items, CancellationToken cancellationToken)
    {
        var lineIds = items.Select(i => i.RequisitionLineId).Distinct().ToList();
        var found = await lines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        var byLine = found.ToDictionary(l => l.Id);
        var requisitionIds = found.Select(l => l.PurchaseRequisitionId).Distinct().ToList();
        var headers = await requisitions.ListAsync(r => requisitionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var byRequisition = headers.ToDictionary(r => r.Id);
        if (byLine.Count != lineIds.Count || byRequisition.Count != requisitionIds.Count)
        {
            throw ProcurementErrors.RuleViolation(ItemsField, "One or more requisition lines were not found.");
        }

        var prepared = new List<PreparedConversionLine>();
        var quantities = new Dictionary<Guid, decimal>();
        for (var index = 0; index < items.Count; index++)
        {
            var line = byLine[items[index].RequisitionLineId];
            var requisition = byRequisition[line.PurchaseRequisitionId];
            if (!RequisitionStatuses.IsConvertible(requisition.Status))
            {
                throw ProcurementErrors.RuleViolation(Field(index, "requisition_line_id"), $"Requisition {requisition.RequisitionNumber} is {requisition.Status} and cannot be converted.");
            }

            var quantity = Round(items[index].Quantity ?? 0m);
            if (quantity <= 0m)
            {
                throw ProcurementErrors.RuleViolation(Field(index, "quantity"), "The quantity must be greater than zero.");
            }

            quantities[line.Id] = quantities.GetValueOrDefault(line.Id) + quantity;
            if (quantities[line.Id] > line.RemainingConvertibleQuantity)
            {
                throw ProcurementErrors.RuleViolation(Field(index, "quantity"), $"The quantity {quantities[line.Id].ToString("0.####", CultureInfo.InvariantCulture)} exceeds the remaining {line.RemainingConvertibleQuantity.ToString("0.####", CultureInfo.InvariantCulture)} of \"{line.Description}\".");
            }

            prepared.Add(Prepare(requisition, line, quantity));
        }

        var currencies = items.Select(i => byRequisition[byLine[i.RequisitionLineId].PurchaseRequisitionId].Currency.ToUpperInvariant()).Distinct(StringComparer.Ordinal).ToList();
        return currencies.Count > 1
            ? throw ProcurementErrors.RuleViolation(ItemsField, "Requisitions in different currencies cannot be converted together.")
            : new ConversionPlan(prepared, [.. headers.OrderBy(h => h.Id)], byLine, quantities, currencies.FirstOrDefault() ?? DefaultCurrency);
    }
}
