// <copyright file="ProductionOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionOrders;
using FluentValidation;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads the bodies of the production order endpoints.</summary>
public static class ProductionOrderPayload
{
    /// <summary>Reads a new order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateProductionOrderCommand> OrderAsync(JsonElement body, IValidator<CreateProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateProductionOrderCommand
        {
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            TargetQuantity = reader.ReadDecimal(body, "target_quantity"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            BomId = reader.ReadGuid(body, "bom_id"),
            RoutingId = reader.ReadGuid(body, "routing_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ReceiptWarehouseId = reader.ReadGuid(body, "receipt_warehouse_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads new planned dates.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RescheduleProductionOrderCommand> ScheduleAsync(Guid id, JsonElement body, IValidator<RescheduleProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RescheduleProductionOrderCommand
        {
            Id = id,
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            AllowOverload = reader.ReadBoolean(body, "allow_overload"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reason of a cancellation.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelProductionOrderCommand> CancellationAsync(Guid id, JsonElement body, IValidator<CancelProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelProductionOrderCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <exception cref="Application.Exceptions.RequestValidationException">The date is not a date.</exception>
    /// <summary>Reads the optional posting date of a close.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body, if any.</param>
    /// <returns>The command.</returns>
    public static CloseProductionOrderCommand Closing(Guid id, JsonElement? body)
    {
        var reader = new JsonFieldReader();
        var date = reader.ReadDateOnly(body ?? default, "posting_date");
        return reader.TypeErrors.Count == 0
            ? new CloseProductionOrderCommand { Id = id, PostingDate = date }
            : throw new Application.Exceptions.RequestValidationException(reader.TypeErrors);
    }

    /// <summary>Reads a component issue.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueMaterialsCommand> IssueAsync(Guid id, JsonElement body, IValidator<IssueMaterialsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueMaterialsCommand
        {
            Id = id,
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            AllowOverIssue = reader.ReadBoolean(body, "allow_over_issue"),
            Lines = Lines(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an operation confirmation.</summary>
    /// <param name="ids">The order and operation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmOperationCommand> ConfirmationAsync((Guid Order, Guid Operation) ids, JsonElement body, IValidator<ConfirmOperationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmOperationCommand
        {
            Id = ids.Order,
            OperationId = ids.Operation,
            SetupMinutes = reader.ReadDecimal(body, "setup_minutes"),
            RunMinutes = reader.ReadDecimal(body, "run_minutes"),
            LaborMinutes = reader.ReadDecimal(body, "labor_minutes"),
            DowntimeMinutes = reader.ReadDecimal(body, "downtime_minutes"),
            GoodQuantity = reader.ReadDecimal(body, "good_quantity"),
            ScrapQuantity = reader.ReadDecimal(body, "scrap_quantity"),
            ScrapReason = reader.ReadString(body, "scrap_reason"),
            IsFinal = reader.ReadBoolean(body, "is_final"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            OperationPostingUuid = reader.ReadGuid(body, "operation_posting_uuid"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an output receipt.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveOutputCommand> ReceiptAsync(Guid id, JsonElement body, IValidator<ReceiveOutputCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveOutputCommand
        {
            Id = id,
            Quantity = reader.ReadDecimal(body, "quantity"),
            LotNumber = reader.ReadString(body, "lot_number"),
            GenerateLot = reader.ReadBoolean(body, "generate_lot"),
            SerialNumbers = reader.ReadStringList(body, "serial_numbers"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<MaterialIssueInput>?> Lines(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "lines");
        if (!array.HasValue)
        {
            return default;
        }

        IReadOnlyList<MaterialIssueInput>? lines = array.Value is null ? null : [.. array.Value.Select((line, index) => Line(reader, line, index))];
        return new Optional<IReadOnlyList<MaterialIssueInput>?>(lines);
    }

    private static MaterialIssueInput Line(JsonFieldReader reader, JsonElement entry, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
        return new MaterialIssueInput
        {
            LineId = reader.ReadGuid(entry, "line_id", prefix + "line_id"),
            Quantity = reader.ReadDecimal(entry, "quantity", prefix + "quantity"),
            LotId = reader.ReadGuid(entry, "lot_id", prefix + "lot_id"),
        };
    }
}
