// <copyright file="AdvanceReplacementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.AdvanceReplacements;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the advance replacement endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AdvanceReplacementPayload
{
    /// <summary>Reads the body of a new advance replacement.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateAdvanceReplacementCommand> NewAsync(JsonElement body, IValidator<CreateAdvanceReplacementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateAdvanceReplacementCommand
        {
            CustomerReturnId = reader.ReadGuid(body, "customer_return_id"),
            RmaId = reader.ReadGuid(body, "rma_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            OriginalInvoiceId = reader.ReadGuid(body, "original_invoice_id"),
            FaultyProductId = reader.ReadGuid(body, "faulty_product_id"),
            FaultySerialNumber = reader.ReadString(body, "faulty_serial_number"),
            ReplacementProductId = reader.ReadGuid(body, "replacement_product_id"),
            ReplacementSerialNumber = reader.ReadString(body, "replacement_serial_number"),
            ReplacementUnitType = reader.ReadString(body, "replacement_unit_type"),
            RefurbishedItemId = reader.ReadGuid(body, "refurbished_item_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ShippedOn = reader.ReadDateOnly(body, "shipped_on"),
            SlaDays = reader.ReadInt(body, "sla_days"),
            PenaltyAmount = reader.ReadDecimal(body, "penalty_amount"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the receipt of a defective unit.</summary>
    /// <param name="id">The advance replacement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveDefectiveCommand> ReceiveAsync(Guid id, JsonElement body, IValidator<ReceiveDefectiveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveDefectiveCommand { Id = id, Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the billing of an overdue replacement.</summary>
    /// <param name="id">The advance replacement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BillOverdueCommand> BillAsync(Guid id, JsonElement body, IValidator<BillOverdueCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BillOverdueCommand { Id = id, Force = reader.ReadBoolean(body, "force") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
