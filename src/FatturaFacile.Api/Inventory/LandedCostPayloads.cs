// <copyright file="LandedCostPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.LandedCosts;
using FluentValidation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the landed cost routes, reporting values of the wrong type with the validation errors.
/// </summary>
public static class LandedCostPayloads
{
    /// <summary>Reads the body of a new landed cost document.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateInventoryLandedCostCommand> CreateAsync(JsonElement body, IValidator<CreateInventoryLandedCostCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInventoryLandedCostCommand
        {
            DocumentDate = reader.ReadDateOnly(body, "document_date"),
            CostType = reader.ReadString(body, "cost_type"),
            AllocationKey = reader.ReadString(body, "allocation_key"),
            Currency = reader.ReadString(body, "currency"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            TotalAmount = reader.ReadDecimal(body, "total_amount"),
            SupplierInvoiceId = reader.ReadGuid(body, "supplier_invoice_id"),
            Notes = reader.ReadString(body, "notes"),
            ReceiptIds = reader.ReadStringList(body, "receipt_ids"),
            PurchaseOrderIds = reader.ReadStringList(body, "purchase_order_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an allocation preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewInventoryLandedCostQuery> PreviewAsync(JsonElement body, IValidator<PreviewInventoryLandedCostQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewInventoryLandedCostQuery
        {
            DocumentDate = reader.ReadDateOnly(body, "document_date"),
            CostType = reader.ReadString(body, "cost_type"),
            AllocationKey = reader.ReadString(body, "allocation_key"),
            Currency = reader.ReadString(body, "currency"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            TotalAmount = reader.ReadDecimal(body, "total_amount"),
            SupplierInvoiceId = reader.ReadGuid(body, "supplier_invoice_id"),
            Notes = reader.ReadString(body, "notes"),
            ReceiptIds = reader.ReadStringList(body, "receipt_ids"),
            PurchaseOrderIds = reader.ReadStringList(body, "purchase_order_ids"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reversal.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The body (may be empty).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReverseInventoryLandedCostCommand> ReverseAsync(Guid id, JsonElement? body, IValidator<ReverseInventoryLandedCostCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseInventoryLandedCostCommand
        {
            Id = id,
            Reason = body is { ValueKind: JsonValueKind.Object } json ? reader.ReadString(json, "reason") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
