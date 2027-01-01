// <copyright file="ConsignmentStockPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ConsignmentStock;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.ConsignmentStock;

/// <summary>
/// Reads the request bodies of the consignment stock endpoints, reporting wrong JSON types per field.
/// </summary>
public static class ConsignmentStockPayload
{
    /// <summary>Reads an agreement.</summary>
    /// <param name="id">The agreement to change; null to create.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveConsignmentAgreementCommand> AgreementAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveConsignmentAgreementCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveConsignmentAgreementCommand(
            id,
            reader.ReadGuid(body, "partner_id"),
            reader.ReadString(body, "direction"),
            reader.ReadString(body, "agreement_type"),
            reader.ReadString(body, "fiscal_jurisdiction"),
            reader.ReadInt(body, "statutory_max_days_limit"),
            reader.ReadBoolean(body, "auto_invoice_on_expiry"),
            reader.ReadDecimal(body, "min_stock_threshold"),
            reader.ReadDecimal(body, "max_stock_threshold"),
            reader.ReadString(body, "status"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a dispatch.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DispatchConsignmentCommand> DispatchAsync(
        Guid agreementId,
        JsonElement body,
        IValidator<DispatchConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var input = new ConsignmentDispatchInput(DispatchLines(reader, body))
        {
            OriginWarehouseId = reader.ReadGuid(body, "origin_warehouse_id").Value,
            DeliveryDate = reader.ReadDateOnly(body, "delivery_date").Value,
            SupplierDdtNumber = reader.ReadString(body, "supplier_ddt_number").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(new DispatchConsignmentCommand(agreementId, input), validator, cancellationToken);
    }

    /// <summary>Reads a restock.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplenishConsignmentCommand> ReplenishAsync(
        Guid agreementId,
        JsonElement body,
        IValidator<ReplenishConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReplenishConsignmentCommand(agreementId, reader.ReadGuid(body, "origin_warehouse_id").Value, DispatchLines(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a return.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReturnConsignmentCommand> ReturnAsync(
        Guid agreementId,
        JsonElement body,
        IValidator<ReturnConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var lines = Rows(reader, body, (row, prefix) => new ReturnLineInput(
            reader.ReadGuid(row, "lot_position_id", prefix + "lot_position_id").Value,
            reader.ReadGuid(row, "product_id", prefix + "product_id").Value,
            reader.ReadDecimal(row, "quantity", prefix + "quantity").Value));
        var command = new ReturnConsignmentCommand(
            agreementId,
            reader.ReadGuid(body, "destination_warehouse_id").Value,
            reader.ReadString(body, "notes").Value,
            lines);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a consumption declaration.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeclareConsumptionCommand> ConsumptionAsync(
        Guid agreementId,
        JsonElement body,
        IValidator<DeclareConsumptionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var lines = Rows(reader, body, (row, prefix) => new ConsumptionLineInput(
            reader.ReadGuid(row, "product_id", prefix + "product_id").Value,
            reader.ReadDecimal(row, "consumed_qty", prefix + "consumed_qty").Value,
            reader.ReadDecimal(row, "counted_remaining_qty", prefix + "counted_remaining_qty").Value));
        var command = new DeclareConsumptionCommand(
            agreementId,
            reader.ReadString(body, "mode").Value,
            reader.ReadDateOnly(body, "period_date").Value,
            reader.ReadString(body, "notes").Value,
            lines);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<DispatchLineInput> DispatchLines(JsonFieldReader reader, JsonElement body) =>
        Rows(reader, body, (row, prefix) => new DispatchLineInput(
            reader.ReadGuid(row, "product_id", prefix + "product_id").Value,
            reader.ReadDecimal(row, "quantity", prefix + "quantity").Value)
        {
            BatchOrSerialNumber = reader.ReadString(row, "batch_or_serial_number", prefix + "batch_or_serial_number").Value,
            UnitPrice = reader.ReadDecimal(row, "unit_price", prefix + "unit_price").Value,
            TaxRate = reader.ReadDecimal(row, "tax_rate", prefix + "tax_rate").Value,
        });

    private static List<T> Rows<T>(JsonFieldReader reader, JsonElement body, Func<JsonElement, string, T> read) =>
        reader.ReadArray(body, "lines").Value?
            .Select((row, index) => read(row, string.Create(CultureInfo.InvariantCulture, $"lines.{index}.")))
            .ToList() ?? [];
}
