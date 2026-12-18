// <copyright file="PurchaseOrderLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Replaces the lines of a draft purchase order and recomputes its totals (Laravel "ProcurementService::writeOrderLines").
/// A line takes its price from the request, else from its agreement line, else from the valid price of its supplier
/// catalogue entry; discounts cascade (the supplier default applies when the line names none); agreement lines release
/// their quantity and the agreement consumes the net amount of the order.
/// </summary>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="catalogs">The supplier catalogue.</param>
/// <param name="prices">The supplier prices.</param>
/// <param name="contractLines">The agreement lines.</param>
/// <param name="contracts">The agreements.</param>
/// <param name="consumption">The release of the agreement consumption.</param>
/// <param name="projects">The projects.</param>
public sealed class PurchaseOrderLineWriter(
    IRepository<PurchaseOrderLine> lines,
    IRepository<SupplierCatalog> catalogs,
    IRepository<SupplierPriceList> prices,
    IRepository<SupplierContractLine> contractLines,
    IRepository<SupplierContract> contracts,
    PurchaseOrderContractConsumption consumption,
    IProjectLookup projects)
{
    private const string ContractField = "supplier_contract_id";
    private const string DefaultDescription = "Item";
    private const string DefaultCascadeKey = "default_discount_cascade";

    /// <summary>
    /// Reads the default discount cascade a supplier stores in its metadata.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <returns>The steps, or <see langword="null"/> when the supplier has no default; a step that is not a number is
    /// returned as -1 so that the normalization refuses it.</returns>
    public static IReadOnlyList<decimal>? DefaultCascadeOf(Supplier supplier)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        try
        {
            return JsonNode.Parse(supplier.Metadata) is JsonObject root && root[DefaultCascadeKey] is JsonArray steps
                ? [.. steps.Select(ReadStep)]
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Replaces the lines of an order; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The order (draft).</param>
    /// <param name="supplier">The supplier of the order.</param>
    /// <param name="contract">The agreement of the order, or <see langword="null"/>.</param>
    /// <param name="inputs">The new lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines and the totals are written.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line cannot be priced or exceeds the agreement (422).</exception>
    public Task WriteAsync(PurchaseOrder order, Supplier supplier, SupplierContract? contract, IReadOnlyList<PurchaseOrderLineInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(order, supplier, contract, inputs, cancellationToken);
    }

    private static decimal ReadStep(JsonNode? step) =>
        step is JsonValue value && decimal.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : -1m;

    private static string Field(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static string Position(int index) => (index + 1).ToString(CultureInfo.InvariantCulture);

    private static decimal PriceOf(PurchaseOrderLineInput input, SupplierContractLine? contractLine, decimal? listPrice, int index)
    {
        var chosen = input.UnitPrice ?? contractLine?.UnitPrice ?? listPrice;
        return chosen is { } price
            ? ProcurementDecimal.Round(price, 4)
            : throw ProcurementErrors.RuleViolation(Field(index, "unit_price"), $"Line {Position(index)} has no price and no valid supplier price list covers it.");
    }

    private static void EnsureCovers(SupplierContractLine contractLine, decimal ordered, DateOnly day, int index)
    {
        var field = Field(index, "supplier_contract_line_id");
        if (!contractLine.IsPriceValidOn(day))
        {
            throw ProcurementErrors.RuleViolation(field, $"The agreed price of line {Position(index)} is not valid on the order date.");
        }

        if (contractLine.RemainingQuantity is { } remaining && ordered > remaining)
        {
            throw ProcurementErrors.RuleViolation(field, $"Line {Position(index)} exceeds the remaining quantity of the agreement ({ProcurementDecimal.Text(remaining, 4)}).");
        }
    }

    private async Task WriteCoreAsync(PurchaseOrder order, Supplier supplier, SupplierContract? contract, IReadOnlyList<PurchaseOrderLineInput> inputs, CancellationToken cancellationToken)
    {
        await consumption.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        foreach (var old in await lines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(old);
        }

        var net = 0m;
        var tax = 0m;
        var defaultCascade = DefaultCascadeOf(supplier);
        for (var index = 0; index < inputs.Count; index++)
        {
            var line = await BuildAsync(order, supplier, contract, inputs[index], index, defaultCascade, cancellationToken).ConfigureAwait(false);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            net += line.LineNetAmount;
            tax += line.LineTaxAmount;
        }

        if (contract is not null)
        {
            var consumed = ProcurementDecimal.Round(contract.ConsumedAmount + net);
            if (contract.TotalCommittedAmount > 0m && consumed > contract.TotalCommittedAmount)
            {
                throw ProcurementErrors.RuleViolation(ContractField, "The order exceeds the remaining amount of the framework agreement.");
            }

            contract.Consume(net);
            contracts.Update(contract);
        }

        order.SetTotals(net, tax, net + tax);
    }

    private async Task<PurchaseOrderLine> BuildAsync(PurchaseOrder order, Supplier supplier, SupplierContract? contract, PurchaseOrderLineInput input, int index, IReadOnlyList<decimal>? defaultCascade, CancellationToken cancellationToken)
    {
        var ordered = ProcurementDecimal.Round(input.QuantityOrdered!.Value, 4);
        var catalog = await CatalogOfAsync(supplier, input, index, cancellationToken).ConfigureAwait(false);
        var listPrice = catalog is null ? null : await ListPriceAsync(catalog, order, ordered, cancellationToken).ConfigureAwait(false);
        var contractLine = input.SupplierContractLineId is { } contractLineId
            ? await ContractLineForAsync(contract, contractLineId, ordered, order.Date, index, cancellationToken).ConfigureAwait(false)
            : null;
        if (catalog is null && contractLine?.SupplierCatalogId is { } fallbackCatalog)
        {
            catalog = await catalogs.GetByIdAsync(fallbackCatalog, cancellationToken).ConfigureAwait(false);
        }

        var grossPrice = PriceOf(input, contractLine, listPrice, index);
        var taxRate = ProcurementDecimal.Round(input.TaxRate ?? contractLine?.TaxRate ?? PurchaseOrderLine.DefaultTaxRate);
        var cascade = PurchasePricing.NormalizeCascade(input.DiscountCascade ?? defaultCascade);
        var net = PurchasePricing.LineNet(ordered, grossPrice, cascade);
        var tax = PurchasePricing.Tax(net, taxRate);
        var unitPrice = grossPrice;
        if (cascade.Count > 0)
        {
            listPrice ??= grossPrice;
            unitPrice = PurchasePricing.NetUnitPrice(grossPrice, cascade);
        }

        var uom = ProcurementInputs.Text(input.Uom) ?? contractLine?.Uom ?? catalog?.Uom ?? PurchaseOrderLine.DefaultUom;
        var factor = PurchasePricing.ConversionFactor(input.UomConversionFactor);
        var description = ProcurementInputs.Text(input.Description) ?? contractLine?.Description ?? catalog?.Name ?? DefaultDescription;
        var line = new PurchaseOrderLine(order.Id, index + 1, description, ordered);
        line.AssignTenant(order.TenantId);
        line.LinkSources(catalog?.Id, contractLine?.Id);
        line.SetExpectedDelivery(input.ExpectedDeliveryDate);
        if (input.ProjectId is { } projectId && !await projects.ExistsAsync(projectId, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation(Field(index, "project_id"), "The project does not exist in the active company.");
        }

        if (input.CostCenterId is not null || input.ProjectId is not null || input.SalesOrderLineId is not null)
        {
            line.SetOrigin(input.CostCenterId, input.ProjectId, input.SalesOrderLineId, input.SalesOrderLineId);
        }

        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = uom,
            BaseUom = ProcurementInputs.Text(input.BaseUom) ?? uom,
            UomConversionFactor = factor,
            QuantityBaseOrdered = PurchasePricing.ToBase(ordered, factor),
            DiscountCascade = PurchaseOrderPresenter.WriteCascade(cascade),
            DiscountPercentEffective = PurchasePricing.EffectivePercent(cascade),
            UnitPrice = unitPrice,
            ListUnitPrice = listPrice is { } list ? ProcurementDecimal.Round(list, 4) : null,
            UnitWeight = input.UnitWeight is { } weight ? ProcurementDecimal.Round(weight, 4) : null,
            TaxRate = taxRate,
            LineNetAmount = net,
            LineTaxAmount = tax,
            LineTotalAmount = net + tax,
        });
        if (contractLine is not null)
        {
            contractLine.Release(ordered);
            contractLines.Update(contractLine);
        }

        return line;
    }

    private async Task<SupplierCatalog?> CatalogOfAsync(Supplier supplier, PurchaseOrderLineInput input, int index, CancellationToken cancellationToken)
    {
        if (input.SupplierCatalogId is not { } id)
        {
            return null;
        }

        var catalog = await catalogs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return catalog is not null && catalog.SupplierId == supplier.Id
            ? catalog
            : throw ProcurementErrors.RuleViolation(Field(index, "supplier_catalog_id"), $"The catalogue entry of line {Position(index)} does not belong to the supplier.");
    }

    private async Task<decimal?> ListPriceAsync(SupplierCatalog catalog, PurchaseOrder order, decimal ordered, CancellationToken cancellationToken)
    {
        var currency = order.Currency.ToUpperInvariant();
        var candidates = await prices.ListAsync(p => p.SupplierCatalogId == catalog.Id && p.Currency == currency, cancellationToken).ConfigureAwait(false);
        return SupplierPriceResolver.Resolve(candidates, ordered, order.Date)?.UnitPrice;
    }

    private async Task<SupplierContractLine> ContractLineForAsync(SupplierContract? contract, Guid contractLineId, decimal ordered, DateOnly day, int index, CancellationToken cancellationToken)
    {
        var field = Field(index, "supplier_contract_line_id");
        var found = contract is null ? null : await contractLines.GetByIdAsync(contractLineId, cancellationToken).ConfigureAwait(false);
        var contractLine = found is not null && found.SupplierContractId == contract!.Id
            ? found
            : throw ProcurementErrors.RuleViolation(field, "The agreement line does not belong to the agreement of the order.");
        EnsureCovers(contractLine, ordered, day, index);
        return contractLine;
    }
}
