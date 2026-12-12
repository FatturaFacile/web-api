// <copyright file="GradingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.Grading;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the grading and refurbished item endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class GradingPayload
{
    /// <summary>Reads the body of a grading inspection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordGradingInspectionCommand> InspectionAsync(JsonElement body, IValidator<RecordGradingInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordGradingInspectionCommand
        {
            CustomerReturnId = reader.ReadGuid(body, "customer_return_id"),
            CustomerReturnLineId = reader.ReadGuid(body, "customer_return_line_id"),
            RmaId = reader.ReadGuid(body, "rma_id"),
            RmaLineId = reader.ReadGuid(body, "rma_line_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            LotNumber = reader.ReadString(body, "lot_number"),
            QuantityInspected = reader.ReadDecimal(body, "quantity_inspected"),
            Grade = reader.ReadString(body, "grade"),
            Disposition = reader.ReadString(body, "disposition"),
            Checklist = reader.ReadStructure(body, "checklist"),
            PhotoUrls = reader.ReadStringList(body, "photo_urls"),
            OriginalUnitCost = reader.ReadDecimal(body, "original_unit_cost"),
            DevaluationPercent = reader.ReadDecimal(body, "devaluation_percent"),
            RefurbishmentCost = reader.ReadDecimal(body, "refurbishment_cost"),
            SuggestedSalePrice = reader.ReadDecimal(body, "suggested_sale_price"),
            TargetWarehouseId = reader.ReadGuid(body, "target_warehouse_id"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            InspectorNotes = reader.ReadString(body, "inspector_notes"),
            WorkOrderStatus = reader.ReadString(body, "work_order_status"),
            WorkOrderSteps = reader.ReadStructure(body, "work_order_steps"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the completion of a work order.</summary>
    /// <param name="id">The refurbished item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteWorkOrderCommand> WorkOrderAsync(Guid id, JsonElement body, IValidator<CompleteWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteWorkOrderCommand
        {
            Id = id,
            WorkOrderStatus = reader.ReadString(body, "work_order_status"),
            WorkOrderSteps = reader.ReadStructure(body, "work_order_steps"),
            RefurbishmentCost = reader.ReadDecimal(body, "refurbishment_cost"),
            SuggestedSalePrice = reader.ReadDecimal(body, "suggested_sale_price"),
            IsAvailable = reader.ReadBoolean(body, "is_available"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
