// <copyright file="PurchaseOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a purchase order create or update request: supplier_id, po_number, order_date, expected_delivery_date,
/// order_type, currency, exchange_rate, exchange_rate_date, exchange_rate_source, supplier_contract_id,
/// purchase_requisition_id, project_id, cost_center_id, department_id, branch_id, payment_terms_code, incoterms,
/// shipping_address, notes and the lines (description, quantity_ordered, unit_price, uom, tax_rate, supplier_catalog_id,
/// supplier_contract_line_id, base_uom, uom_conversion_factor, discount_cascade, unit_weight, expected_delivery_date).
/// </summary>
public sealed class PurchaseOrderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PurchaseOrderInput _input;

    private PurchaseOrderPayload(JsonFieldReader reader, PurchaseOrderInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseOrderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines");
        var input = new PurchaseOrderInput
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            PoNumber = reader.ReadString(body, "po_number"),
            OrderDate = reader.ReadDateOnly(body, "order_date"),
            ExpectedDeliveryDate = reader.ReadDateOnly(body, "expected_delivery_date"),
            OrderType = reader.ReadString(body, "order_type"),
            Currency = reader.ReadString(body, "currency"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            ExchangeRateDate = reader.ReadDateOnly(body, "exchange_rate_date"),
            ExchangeRateSource = reader.ReadString(body, "exchange_rate_source"),
            SupplierContractId = reader.ReadGuid(body, "supplier_contract_id"),
            PurchaseRequisitionId = reader.ReadGuid(body, "purchase_requisition_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            BranchId = reader.ReadGuid(body, "branch_id"),
            PaymentTermsCode = reader.ReadString(body, "payment_terms_code"),
            Incoterms = reader.ReadString(body, "incoterms"),
            ShippingAddress = ReadAddress(reader, body),
            Notes = reader.ReadString(body, "notes"),
            Lines = lines.HasValue
                ? new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList())
                : default,
        };
        return new PurchaseOrderPayload(reader, input);
    }

    /// <summary>
    /// Builds the create command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateProcurementOrderCommand> EnsureCreateAsync(IValidator<CreateProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateProcurementOrderCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateProcurementOrderCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateProcurementOrderCommand(id, _input), validator, cancellationToken);

    private static Optional<string?> ReadAddress(JsonFieldReader reader, JsonElement body)
    {
        var address = reader.ReadStructure(body, "shipping_address");
        return address.HasValue ? new Optional<string?>(address.Value?.GetRawText()) : default;
    }

    private static PurchaseOrderLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PurchaseOrderLineInput
        {
            Description = reader.ReadString(line, "description", key + "description").Value,
            QuantityOrdered = reader.ReadDecimal(line, "quantity_ordered", key + "quantity_ordered").Value,
            UnitPrice = reader.ReadDecimal(line, "unit_price", key + "unit_price").Value,
            Uom = reader.ReadString(line, "uom", key + "uom").Value,
            TaxRate = reader.ReadDecimal(line, "tax_rate", key + "tax_rate").Value,
            SupplierCatalogId = reader.ReadGuid(line, "supplier_catalog_id", key + "supplier_catalog_id").Value,
            SupplierContractLineId = reader.ReadGuid(line, "supplier_contract_line_id", key + "supplier_contract_line_id").Value,
            BaseUom = reader.ReadString(line, "base_uom", key + "base_uom").Value,
            UomConversionFactor = reader.ReadDecimal(line, "uom_conversion_factor", key + "uom_conversion_factor").Value,
            DiscountCascade = reader.ReadDecimalList(line, "discount_cascade", key + "discount_cascade").Value,
            UnitWeight = reader.ReadDecimal(line, "unit_weight", key + "unit_weight").Value,
            ExpectedDeliveryDate = reader.ReadDateOnly(line, "expected_delivery_date", key + "expected_delivery_date").Value,
        };
    }
}
