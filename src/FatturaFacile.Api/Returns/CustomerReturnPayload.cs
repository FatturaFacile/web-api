// <copyright file="CustomerReturnPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Returns.CustomerReturns;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the customer return endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class CustomerReturnPayload
{
    /// <summary>Reads the body of a customer return.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomerReturnCommand> NewAsync(JsonElement body, IValidator<CreateCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomerReturnCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            Channel = reader.ReadString(body, "channel"),
            RequestedOn = reader.ReadDateOnly(body, "requested_on"),
            OverrideWindow = reader.ReadBoolean(body, "override_window"),
            RestockingFeePercent = reader.ReadDecimal(body, "restocking_fee_percent"),
            Carrier = reader.ReadString(body, "carrier"),
            ReturnTrackingNumber = reader.ReadString(body, "return_tracking_number"),
            PhotoUrls = reader.ReadStringList(body, "photo_urls"),
            CustomerNotes = reader.ReadString(body, "customer_notes"),
            InternalNotes = reader.ReadString(body, "internal_notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", detailed: true)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an eligibility check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<CheckReturnEligibilityQuery> EligibilityAsync(JsonElement body, IValidator<CheckReturnEligibilityQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckReturnEligibilityQuery
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            RequestedOn = reader.ReadDateOnly(body, "requested_on"),
            RestockingFeePercent = reader.ReadDecimal(body, "restocking_fee_percent"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", detailed: false)),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of the approval of a customer return.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveCustomerReturnCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveCustomerReturnCommand { Id = id, WarehouseId = reader.ReadGuid(body, "warehouse_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the receipt of a customer return.</summary>
    /// <param name="id">The customer return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveCustomerReturnCommand> ReceiveAsync(Guid id, JsonElement body, IValidator<ReceiveCustomerReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveCustomerReturnCommand
        {
            Id = id,
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) =>
            {
                var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
                return new ReceiveLineInput { Id = reader.ReadGuid(row, "id", prefix + "id"), QuantityReceived = reader.ReadDecimal(row, "quantity_received", prefix + "quantity_received") };
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a credit note check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<CheckReturnCreditNoteQuery> CreditNoteCheckAsync(JsonElement body, IValidator<CheckReturnCreditNoteQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckReturnCreditNoteQuery
        {
            CustomerReturnId = reader.ReadGuid(body, "customer_return_id"),
            CreditNoteDate = reader.ReadDateOnly(body, "credit_note_date"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a credit note.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueReturnCreditNoteCommand> CreditNoteAsync(JsonElement body, IValidator<IssueReturnCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueReturnCreditNoteCommand
        {
            CustomerReturnId = reader.ReadGuid(body, "customer_return_id"),
            Date = reader.ReadDateOnly(body, "date"),
            ApplyN22 = reader.ReadBoolean(body, "apply_n2_2"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CustomerReturnLineInput ReadLine(JsonFieldReader reader, JsonElement row, string prefix, bool detailed) =>
        new()
        {
            InvoiceItemId = reader.ReadGuid(row, "invoice_item_id", prefix + "invoice_item_id"),
            DeliveryNoteItemId = reader.ReadGuid(row, "delivery_note_item_id", prefix + "delivery_note_item_id"),
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            SalesOrderItemId = detailed ? reader.ReadGuid(row, "sales_order_item_id", prefix + "sales_order_item_id") : default,
            Description = detailed ? reader.ReadString(row, "description", prefix + "description") : default,
            SerialNumber = detailed ? reader.ReadString(row, "serial_number", prefix + "serial_number") : default,
            LotNumber = detailed ? reader.ReadString(row, "lot_number", prefix + "lot_number") : default,
            ReasonCode = detailed ? reader.ReadString(row, "reason_code", prefix + "reason_code") : default,
            PhotoUrls = detailed ? reader.ReadStringList(row, "photo_urls") : default,
        };
}
