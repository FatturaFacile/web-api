// <copyright file="SupplierReturnPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.SupplierReturns;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the supplier return endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class SupplierReturnPayload
{
    /// <summary>Reads the body of a new supplier return.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSupplierReturnCommand> NewAsync(JsonElement body, IValidator<CreateSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSupplierReturnCommand
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            RmaId = reader.ReadGuid(body, "rma_id"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            Carrier = reader.ReadString(body, "carrier"),
            TrackingNumber = reader.ReadString(body, "tracking_number"),
            Currency = reader.ReadString(body, "currency"),
            CreditExpected = reader.ReadDecimal(body, "credit_expected"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the change of a supplier return.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSupplierReturnCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSupplierReturnCommand
        {
            Id = id,
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            RmaId = reader.ReadGuid(body, "rma_id"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            Carrier = reader.ReadString(body, "carrier"),
            TrackingNumber = reader.ReadString(body, "tracking_number"),
            Currency = reader.ReadString(body, "currency"),
            CreditExpected = reader.ReadDecimal(body, "credit_expected"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the shipment of a supplier return.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ShipSupplierReturnCommand> ShipAsync(Guid id, JsonElement body, IValidator<ShipSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ShipSupplierReturnCommand
        {
            Id = id,
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Carrier = reader.ReadString(body, "carrier"),
            TrackingNumber = reader.ReadString(body, "tracking_number"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the credit received for a supplier return.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreditSupplierReturnCommand> CreditAsync(Guid id, JsonElement body, IValidator<CreditSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreditSupplierReturnCommand { Id = id, CreditReceived = reader.ReadDecimal(body, "credit_received") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static SupplierReturnLineInput ReadLine(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new SupplierReturnLineInput
        {
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            Description = reader.ReadString(row, "description", prefix + "description"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            UnitCost = reader.ReadDecimal(row, "unit_cost", prefix + "unit_cost"),
            GoodsReceiptItemId = reader.ReadGuid(row, "goods_receipt_item_id", prefix + "goods_receipt_item_id"),
            RmaLineId = reader.ReadGuid(row, "rma_line_id", prefix + "rma_line_id"),
            SerialNumber = reader.ReadString(row, "serial_number", prefix + "serial_number"),
            LotNumber = reader.ReadString(row, "lot_number", prefix + "lot_number"),
        };
    }
}
