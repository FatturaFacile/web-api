// <copyright file="ConsignmentDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// A consumption declaration with the document it generated.
/// </summary>
public sealed class ConsignmentDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string DeclarationType { get; set; } = ConsignmentVocabulary.PeriodicDeclaration;

    /// <summary>Gets or sets the period date.</summary>
    public DateOnly PeriodDate { get; set; }

    /// <summary>Gets or sets who reported.</summary>
    public Guid? ReportedByUserId { get; set; }

    /// <summary>Gets or sets the consumed lines.</summary>
    public string ConsumedLinesJson { get; set; } = "[]";

    /// <summary>Gets or sets the generated invoice or purchase order.</summary>
    public Guid? GeneratedDocumentId { get; set; }

    /// <summary>Gets or sets the kind of the generated document.</summary>
    public string? GeneratedDocumentType { get; set; }

    /// <summary>Gets or sets the net total.</summary>
    public decimal TotalNet { get; set; }

    /// <summary>Gets or sets the gross total.</summary>
    public decimal TotalGross { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ConsignmentVocabulary.Draft;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
