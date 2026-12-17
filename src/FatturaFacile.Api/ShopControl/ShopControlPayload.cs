// <copyright file="ShopControlPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProductionMasterData;
using FatturaFacile.Application.ShopControl.Oee;
using FatturaFacile.Application.ShopControl.Quality;
using FatturaFacile.Application.ShopControl.Subcontracting;
using FluentValidation;

namespace FatturaFacile.Api.ShopControl;

/// <summary>Reads the bodies of subcontracting, production quality and OEE.</summary>
public static class ShopControlPayload
{
    /// <summary>Reads a subcontract dispatch.</summary>
    /// <param name="id">The production order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SendSubcontractCommand> SendAsync(Guid id, JsonElement body, IValidator<SendSubcontractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SendSubcontractCommand
        {
            Id = id,
            ProductionOrderOperationId = reader.ReadGuid(body, "production_order_operation_id"),
            SubcontractorContactId = reader.ReadGuid(body, "subcontractor_contact_id"),
            SubcontractWarehouseId = reader.ReadGuid(body, "subcontract_warehouse_id"),
            SourceWarehouseId = reader.ReadGuid(body, "source_warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            Notes = reader.ReadString(body, "notes"),
            Components = JsonLines.Read(reader, body, "components", (line, prefix) => new SubcontractComponentInput
            {
                LineId = reader.ReadGuid(line, "line_id", prefix + "line_id"),
                Quantity = reader.ReadDecimal(line, "quantity", prefix + "quantity"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a subcontract receipt.</summary>
    /// <param name="id">The subcontract order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveSubcontractCommand> ReceiveAsync(Guid id, JsonElement body, IValidator<ReceiveSubcontractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveSubcontractCommand
        {
            Id = id,
            GoodQuantity = reader.ReadDecimal(body, "good_quantity"),
            ScrapQuantity = reader.ReadDecimal(body, "scrap_quantity"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an inspection plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateQualityPlanCommand> PlanAsync(JsonElement body, IValidator<CreateQualityPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateQualityPlanCommand
        {
            PlanCode = reader.ReadString(body, "plan_code"),
            Name = reader.ReadString(body, "name"),
            InspectionType = reader.ReadString(body, "inspection_type"),
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            Description = reader.ReadString(body, "description"),
            AcceptanceDefectLimit = reader.ReadInt(body, "acceptance_defect_limit"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Characteristics = JsonLines.Read(reader, body, "characteristics", (line, prefix) => Characteristic(reader, line, prefix)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an inspection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordInspectionCommand> InspectionAsync(JsonElement body, IValidator<RecordInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordInspectionCommand
        {
            QualityPlanId = reader.ReadGuid(body, "quality_plan_id"),
            InspectionPoint = reader.ReadString(body, "inspection_point"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            ProductionOrderOperationId = reader.ReadGuid(body, "production_order_operation_id"),
            MaterialMovementId = reader.ReadGuid(body, "material_movement_id"),
            SampleSize = reader.ReadInt(body, "sample_size"),
            DefectCount = reader.ReadInt(body, "defect_count"),
            QuantityInspected = reader.ReadDecimal(body, "quantity_inspected"),
            QuantityRejected = reader.ReadDecimal(body, "quantity_rejected"),
            Notes = reader.ReadString(body, "notes"),
            CharacteristicResults = JsonLines.Read(reader, body, "characteristic_results", (line, prefix) => new InspectionResultInput
            {
                CharacteristicId = reader.ReadGuid(line, "characteristic_id", prefix + "characteristic_id"),
                MeasuredValue = reader.ReadDecimal(line, "measured_value", prefix + "measured_value"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a non-conformance.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RaiseNonConformanceCommand> NonConformanceAsync(JsonElement body, IValidator<RaiseNonConformanceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RaiseNonConformanceCommand
        {
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            Severity = reader.ReadString(body, "severity"),
            DefectType = reader.ReadString(body, "defect_type"),
            Description = reader.ReadString(body, "description"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closure of a non-conformance.</summary>
    /// <param name="id">The non-conformance.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ResolveNonConformanceCommand> ResolveAsync(Guid id, JsonElement body, IValidator<ResolveNonConformanceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveNonConformanceCommand
        {
            Id = id,
            Disposition = reader.ReadString(body, "disposition"),
            CorrectiveAction = reader.ReadString(body, "corrective_action"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a production execution log.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordOeeLogCommand> OeeLogAsync(JsonElement body, IValidator<RecordOeeLogCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordOeeLogCommand
        {
            WorkCenterId = reader.ReadGuid(body, "work_center_id"),
            MachineCenterId = reader.ReadGuid(body, "machine_center_id"),
            Source = reader.ReadString(body, "source"),
            PeriodStart = reader.ReadDate(body, "period_start"),
            PeriodEnd = reader.ReadDate(body, "period_end"),
            PlannedDowntimeMinutes = reader.ReadDecimal(body, "planned_downtime_minutes"),
            UnplannedDowntimeMinutes = reader.ReadDecimal(body, "unplanned_downtime_minutes"),
            LossCategory = reader.ReadString(body, "loss_category"),
            GoodUnits = reader.ReadDecimal(body, "good_units"),
            ScrapUnits = reader.ReadDecimal(body, "scrap_units"),
            ReworkUnits = reader.ReadDecimal(body, "rework_units"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static QualityCharacteristicInput Characteristic(JsonFieldReader reader, JsonElement line, string prefix) => new()
    {
        CharacteristicName = reader.ReadString(line, "characteristic_name", prefix + "characteristic_name"),
        TargetValue = reader.ReadDecimal(line, "target_value", prefix + "target_value"),
        MinTolerance = reader.ReadDecimal(line, "min_tolerance", prefix + "min_tolerance"),
        MaxTolerance = reader.ReadDecimal(line, "max_tolerance", prefix + "max_tolerance"),
        Uom = reader.ReadString(line, "uom", prefix + "uom"),
        InspectionMethod = reader.ReadString(line, "inspection_method", prefix + "inspection_method"),
        IsCritical = reader.ReadBoolean(line, "is_critical", prefix + "is_critical"),
    };
}
