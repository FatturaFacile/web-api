// <copyright file="RecordGradingInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Records the inspection and grading of a returned unit, with its mandatory photo evidence
/// ("POST /api/v1/returns/grading-inspections", Laravel "ReturnGradingService::inspectAndGrade").
/// </summary>
public sealed record RecordGradingInspectionCommand : ICommand<ReturnGradingInspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the customer return the unit came back with.</summary>
    public Optional<Guid?> CustomerReturnId { get; init; }

    /// <summary>Gets the line of the customer return.</summary>
    public Optional<Guid?> CustomerReturnLineId { get; init; }

    /// <summary>Gets the return authorisation the unit came back with.</summary>
    public Optional<Guid?> RmaId { get; init; }

    /// <summary>Gets the line of the return authorisation.</summary>
    public Optional<Guid?> RmaLineId { get; init; }

    /// <summary>Gets the product inspected.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the quantity inspected.</summary>
    public Optional<decimal?> QuantityInspected { get; init; }

    /// <summary>Gets the grade: "grade_a", "grade_b", "grade_c" or "scrap_or_supplier".</summary>
    public Optional<string?> Grade { get; init; }

    /// <summary>Gets the disposition: "restock_primary", "convert_b_stock", "return_to_supplier" or "scrap".</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the checklist of the bench.</summary>
    public Optional<JsonElement?> Checklist { get; init; }

    /// <summary>Gets the addresses of the photos of the unit, at least one.</summary>
    public Optional<IReadOnlyList<string>?> PhotoUrls { get; init; }

    /// <summary>Gets the unit cost before the devaluation (default the cost of the product).</summary>
    public Optional<decimal?> OriginalUnitCost { get; init; }

    /// <summary>Gets the devaluation, in percent (default the setting of the company for the grade).</summary>
    public Optional<decimal?> DevaluationPercent { get; init; }

    /// <summary>Gets the cost of the reconditioning of a B-stock unit.</summary>
    public Optional<decimal?> RefurbishmentCost { get; init; }

    /// <summary>Gets the sale price suggested for a B-stock unit.</summary>
    public Optional<decimal?> SuggestedSalePrice { get; init; }

    /// <summary>Gets the warehouse the unit goes to.</summary>
    public Optional<Guid?> TargetWarehouseId { get; init; }

    /// <summary>Gets the supplier the unit goes back to.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the notes of the inspector.</summary>
    public Optional<string?> InspectorNotes { get; init; }

    /// <summary>Gets the status of the work order of a B-stock unit (default "completed").</summary>
    public Optional<string?> WorkOrderStatus { get; init; }

    /// <summary>Gets the steps of the work order of a B-stock unit.</summary>
    public Optional<JsonElement?> WorkOrderSteps { get; init; }
}
