// <copyright file="ReturnGradingInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The inspection and grading of a returned unit at the returns bench, with its photo evidence and the cost devaluation of a B-stock
/// conversion (table "returns_grading_inspections"; Laravel "ReturnGradingInspection").
/// </summary>
/// <param name="inspectionNumber">The inspection number.</param>
/// <param name="productId">The product inspected.</param>
/// <param name="quantityInspected">The quantity inspected.</param>
/// <param name="grade">The grade (see <see cref="ReturnGrades"/>).</param>
/// <param name="disposition">The disposition (see <see cref="GradingDispositions"/>).</param>
/// <param name="inspectedAt">When the unit was inspected.</param>
public sealed class ReturnGradingInspection(string inspectionNumber, Guid productId, decimal quantityInspected, string grade, string disposition, DateTime inspectedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the inspection number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>The maximum length of the inspector notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the inspection number ("GRD-2026-0001").</summary>
    public string InspectionNumber { get; } = CatalogText.Required(inspectionNumber, NumberMaxLength, nameof(inspectionNumber));

    /// <summary>Gets the customer return the unit came back with.</summary>
    public Guid? CustomerReturnId { get; private set; }

    /// <summary>Gets the line of the customer return.</summary>
    public Guid? CustomerReturnLineId { get; private set; }

    /// <summary>Gets the return authorisation the unit came back with.</summary>
    public Guid? RmaId { get; private set; }

    /// <summary>Gets the line of the return authorisation.</summary>
    public Guid? RmaLineId { get; private set; }

    /// <summary>Gets the product inspected.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the quantity inspected.</summary>
    public decimal QuantityInspected { get; } = quantityInspected > 0
        ? quantityInspected
        : throw new ArgumentOutOfRangeException(nameof(quantityInspected), quantityInspected, "The quantity inspected must be greater than zero.");

    /// <summary>Gets the grade.</summary>
    public string Grade { get; } = ReturnGrades.All.Contains(grade, StringComparer.Ordinal)
        ? grade
        : throw new ArgumentOutOfRangeException(nameof(grade), grade, "Unknown grade.");

    /// <summary>Gets the disposition.</summary>
    public string Disposition { get; } = GradingDispositions.All.Contains(disposition, StringComparer.Ordinal)
        ? disposition
        : throw new ArgumentOutOfRangeException(nameof(disposition), disposition, "Unknown disposition.");

    /// <summary>Gets the checklist of the bench, as JSON.</summary>
    public string? ChecklistJson { get; private set; }

    /// <summary>Gets the photos of the unit, as a JSON array of addresses.</summary>
    public string PhotoUrlsJson { get; private set; } = ReturnPhotoUrls.Write([]);

    /// <summary>Gets the unit cost before the devaluation.</summary>
    public decimal OriginalUnitCost { get; private set; }

    /// <summary>Gets the devaluation applied, in percent.</summary>
    public decimal DevaluationPercent { get; private set; }

    /// <summary>Gets the unit cost after the devaluation.</summary>
    public decimal RevaluedUnitCost { get; private set; }

    /// <summary>Gets the warehouse the unit went to.</summary>
    public Guid? TargetWarehouseId { get; private set; }

    /// <summary>Gets the supplier the unit goes back to.</summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>Gets the return to the supplier drafted for the unit.</summary>
    public Guid? SupplierReturnId { get; private set; }

    /// <summary>Gets the refurbished item created for the unit.</summary>
    public Guid? RefurbishedItemId { get; private set; }

    /// <summary>Gets the stock movement of the unit.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <summary>Gets the notes of the inspector.</summary>
    public string? InspectorNotes { get; private set; }

    /// <summary>Gets who inspected the unit.</summary>
    public Guid? InspectedBy { get; private set; }

    /// <summary>Gets when the unit was inspected.</summary>
    public DateTime InspectedAt { get; } = inspectedAt;

    /// <summary>Gets the addresses of the photos of the unit.</summary>
    public IReadOnlyList<string> PhotoUrls => ReturnPhotoUrls.Read(PhotoUrlsJson);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the documents the unit came back with.
    /// </summary>
    /// <param name="customerReturnId">The customer return.</param>
    /// <param name="customerReturnLineId">The line of the customer return.</param>
    /// <param name="rmaId">The return authorisation.</param>
    /// <param name="rmaLineId">The line of the return authorisation.</param>
    public void SetSources(Guid? customerReturnId, Guid? customerReturnLineId, Guid? rmaId, Guid? rmaLineId)
    {
        CustomerReturnId = customerReturnId;
        CustomerReturnLineId = customerReturnLineId;
        RmaId = rmaId;
        RmaLineId = rmaLineId;
    }

    /// <summary>
    /// Sets the unit and the evidence of the bench.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="checklistJson">The checklist, as JSON.</param>
    /// <param name="photoUrls">The addresses of the photos.</param>
    /// <param name="inspectorNotes">The notes of the inspector.</param>
    /// <param name="inspectedBy">Who inspected the unit.</param>
    public void SetEvidence(string? serialNumber, string? lotNumber, string? checklistJson, IReadOnlyList<string> photoUrls, string? inspectorNotes, Guid? inspectedBy)
    {
        ArgumentNullException.ThrowIfNull(photoUrls);
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        ChecklistJson = checklistJson;
        PhotoUrlsJson = ReturnPhotoUrls.Write(photoUrls);
        InspectorNotes = CatalogText.Optional(inspectorNotes, NotesMaxLength, nameof(inspectorNotes));
        InspectedBy = inspectedBy;
    }

    /// <summary>
    /// Sets the costs of the unit.
    /// </summary>
    /// <param name="originalUnitCost">The unit cost before the devaluation.</param>
    /// <param name="devaluationPercent">The devaluation, in percent.</param>
    /// <param name="revaluedUnitCost">The unit cost after the devaluation.</param>
    public void SetCosts(decimal originalUnitCost, decimal devaluationPercent, decimal revaluedUnitCost)
    {
        OriginalUnitCost = originalUnitCost;
        DevaluationPercent = devaluationPercent;
        RevaluedUnitCost = revaluedUnitCost;
    }

    /// <summary>
    /// Sets where the unit went.
    /// </summary>
    /// <param name="targetWarehouseId">The warehouse the unit went to.</param>
    /// <param name="supplierId">The supplier the unit goes back to.</param>
    /// <param name="supplierReturnId">The return to the supplier drafted for the unit.</param>
    /// <param name="refurbishedItemId">The refurbished item created for the unit.</param>
    /// <param name="stockMovementId">The stock movement of the unit.</param>
    public void SetOutcome(Guid? targetWarehouseId, Guid? supplierId, Guid? supplierReturnId, Guid? refurbishedItemId, Guid? stockMovementId)
    {
        TargetWarehouseId = targetWarehouseId;
        SupplierId = supplierId;
        SupplierReturnId = supplierReturnId;
        RefurbishedItemId = refurbishedItemId;
        StockMovementId = stockMovementId;
    }
}
