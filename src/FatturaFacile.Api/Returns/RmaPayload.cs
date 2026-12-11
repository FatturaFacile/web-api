// <copyright file="RmaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.Rmas;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the return authorisation endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class RmaPayload
{
    /// <summary>Reads the body of a new return authorisation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRmaCommand> NewAsync(JsonElement body, IValidator<CreateRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRmaCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            RequestedOn = reader.ReadDateOnly(body, "requested_on"),
            OverrideWindow = reader.ReadBoolean(body, "override_window"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the change of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRmaCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRmaCommand
        {
            Id = id,
            ReasonCode = reader.ReadString(body, "reason_code"),
            RequestedOn = reader.ReadDateOnly(body, "requested_on"),
            OverrideWindow = reader.ReadBoolean(body, "override_window"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the approval of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveRmaCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveRmaCommand { Id = id, WarehouseId = reader.ReadGuid(body, "warehouse_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the refusal of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectRmaCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectRmaCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the receipt of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveRmaCommand> ReceiveAsync(Guid id, JsonElement body, IValidator<ReceiveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveRmaCommand
        {
            Id = id,
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) =>
            {
                var prefix = Prefix(index);
                return new ReceiveRmaLineInput { Id = reader.ReadGuid(row, "id", prefix + "id"), QuantityReceived = reader.ReadDecimal(row, "quantity_received", prefix + "quantity_received") };
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the inspection of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InspectRmaCommand> InspectAsync(Guid id, JsonElement body, IValidator<InspectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InspectRmaCommand
        {
            Id = id,
            Lines = reader.ReadArray(body, "lines").Select((row, index) =>
            {
                var prefix = Prefix(index);
                return new InspectRmaLineInput
                {
                    Id = reader.ReadGuid(row, "id", prefix + "id"),
                    QuantityInspected = reader.ReadDecimal(row, "quantity_inspected", prefix + "quantity_inspected"),
                    Disposition = reader.ReadString(row, "disposition", prefix + "disposition"),
                    WarehouseId = reader.ReadGuid(row, "warehouse_id", prefix + "warehouse_id"),
                    SupplierId = reader.ReadGuid(row, "supplier_id", prefix + "supplier_id"),
                    Notes = reader.ReadString(row, "notes", prefix + "notes"),
                };
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the resolution of a return authorisation.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ResolveRmaCommand> ResolveAsync(Guid id, JsonElement body, IValidator<ResolveRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveRmaCommand
        {
            Id = id,
            ResolutionType = reader.ReadString(body, "resolution_type"),
            RefundAmount = reader.ReadDecimal(body, "refund_amount"),
            CreditNoteReference = reader.ReadString(body, "credit_note_reference"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Prefix(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";

    private static RmaLineInput ReadLine(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = Prefix(index);
        return new RmaLineInput
        {
            InvoiceItemId = reader.ReadGuid(row, "invoice_item_id", prefix + "invoice_item_id"),
            SalesOrderItemId = reader.ReadGuid(row, "sales_order_item_id", prefix + "sales_order_item_id"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            SerialNumber = reader.ReadString(row, "serial_number", prefix + "serial_number"),
            LotNumber = reader.ReadString(row, "lot_number", prefix + "lot_number"),
            ReasonCode = reader.ReadString(row, "reason_code", prefix + "reason_code"),
        };
    }
}
