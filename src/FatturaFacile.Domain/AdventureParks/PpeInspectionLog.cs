// <copyright file="PpeInspectionLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// One inspection of an item of the register.
/// </summary>
public sealed class PpeInspectionLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest inspector name.</summary>
    public const int InspectorNameMaxLength = 150;

    /// <summary>Longest license number.</summary>
    public const int LicenseNumberMaxLength = 60;

    /// <summary>Longest checklist key.</summary>
    public const int ChecklistKeyMaxLength = 60;

    /// <summary>Most checklist points.</summary>
    public const int ChecklistMaxItems = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="PpeInspectionLog"/> class.
    /// </summary>
    /// <param name="ppeAssetId">The inspected item.</param>
    /// <param name="inspectionType">One of <see cref="InspectionTypes"/>.</param>
    /// <param name="outcome">One of <see cref="InspectionOutcomes"/>.</param>
    /// <param name="inspectedOn">The day of the inspection.</param>
    public PpeInspectionLog(Guid ppeAssetId, string inspectionType, string outcome, DateOnly inspectedOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inspectionType);
        ArgumentException.ThrowIfNullOrWhiteSpace(outcome);
        PpeAssetId = ppeAssetId;
        InspectionType = inspectionType;
        Outcome = outcome;
        InspectedOn = inspectedOn;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the inspected item.</summary>
    public Guid PpeAssetId { get; }

    /// <summary>Gets the kind of inspection.</summary>
    public string InspectionType { get; }

    /// <summary>Gets the result.</summary>
    public string Outcome { get; }

    /// <summary>Gets the day of the inspection.</summary>
    public DateOnly InspectedOn { get; }

    /// <summary>Gets or sets the inspector.</summary>
    public string? InspectorName { get; set; }

    /// <summary>Gets or sets the license number of the competent person.</summary>
    public string? InspectorLicenseNumber { get; set; }

    /// <summary>Gets or sets the signature image.</summary>
    public string? Signature { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the checklist.</summary>
    public IReadOnlyList<InspectionChecklistItem> Checklist { get; set; } = [];

    /// <summary>Gets or sets the next due date.</summary>
    public DateOnly? NextDueDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
