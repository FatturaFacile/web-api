// <copyright file="QualityPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Nonconformities;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the quality endpoints.</summary>
public static class QualityPayload
{
    /// <summary>Reads the body of CreateNonconformityCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateNonconformityCommand> CreationAsync(JsonElement body, IValidator<CreateNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateNonconformityCommand
        {
            Source = reader.ReadString(body, "source"),
            DetectedAt = reader.ReadDateOnly(body, "detected_at"),
            MfgNonConformanceId = reader.ReadGuid(body, "mfg_non_conformance_id"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            Priority = reader.ReadString(body, "priority"),
            Department = reader.ReadString(body, "department"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            StockLotId = reader.ReadGuid(body, "stock_lot_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            PurchaseOrderId = reader.ReadGuid(body, "purchase_order_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            InspectionPlanId = reader.ReadGuid(body, "inspection_plan_id"),
            ContainmentAction = reader.ReadString(body, "containment_action"),
            ContainmentType = reader.ReadString(body, "containment_type"),
            AffectedQuantity = reader.ReadDecimal(body, "affected_quantity"),
            BlockedQuantity = reader.ReadDecimal(body, "blocked_quantity"),
            NonQualityCost = reader.ReadDecimal(body, "non_quality_cost"),
            CostCurrency = reader.ReadString(body, "cost_currency"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateNonconformityCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateNonconformityCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateNonconformityCommand
        {
            Id = id,
            RootCause = reader.ReadString(body, "root_cause"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            Priority = reader.ReadString(body, "priority"),
            Department = reader.ReadString(body, "department"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            StockLotId = reader.ReadGuid(body, "stock_lot_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            PurchaseOrderId = reader.ReadGuid(body, "purchase_order_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            InspectionPlanId = reader.ReadGuid(body, "inspection_plan_id"),
            ContainmentAction = reader.ReadString(body, "containment_action"),
            ContainmentType = reader.ReadString(body, "containment_type"),
            AffectedQuantity = reader.ReadDecimal(body, "affected_quantity"),
            BlockedQuantity = reader.ReadDecimal(body, "blocked_quantity"),
            NonQualityCost = reader.ReadDecimal(body, "non_quality_cost"),
            CostCurrency = reader.ReadString(body, "cost_currency"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of InvestigateNonconformityCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InvestigateNonconformityCommand> InvestigationAsync(Guid id, JsonElement body, IValidator<InvestigateNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InvestigateNonconformityCommand { Id = id, OwnerId = reader.ReadGuid(body, "owner_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CloseNonconformityCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseNonconformityCommand> ClosureAsync(Guid id, JsonElement body, IValidator<CloseNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseNonconformityCommand { Id = id, ClosureNotes = reader.ReadString(body, "closure_notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CancelNonconformityCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelNonconformityCommand> CancellationAsync(Guid id, JsonElement body, IValidator<CancelNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelNonconformityCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of TransitionNonconformityCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransitionNonconformityCommand> TransitionAsync(Guid id, JsonElement body, IValidator<TransitionNonconformityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransitionNonconformityCommand { Id = id, To = reader.ReadString(body, "to"), Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
