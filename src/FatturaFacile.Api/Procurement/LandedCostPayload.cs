// <copyright file="LandedCostPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.LandedCosts;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a landed cost request: cost_type, allocation_method, amount, currency, cost_date, description,
/// passive_invoice_id, supplier_id and purchase_receipt_ids.
/// </summary>
public sealed class LandedCostPayload
{
    private readonly JsonFieldReader _reader;
    private readonly LandedCostInput _input;

    private LandedCostPayload(JsonFieldReader reader, LandedCostInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static LandedCostPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new LandedCostInput
        {
            CostType = reader.ReadString(body, "cost_type").Value,
            AllocationMethod = reader.ReadString(body, "allocation_method").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            Currency = reader.ReadString(body, "currency").Value,
            CostDate = reader.ReadDateOnly(body, "cost_date").Value,
            Description = reader.ReadString(body, "description").Value,
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            PurchaseReceiptIds = reader.ReadStringList(body, "purchase_receipt_ids").Value,
        };
        return new LandedCostPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateLandedCostCommand> EnsureAsync(IValidator<CreateLandedCostCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateLandedCostCommand(_input), validator, cancellationToken);
}
