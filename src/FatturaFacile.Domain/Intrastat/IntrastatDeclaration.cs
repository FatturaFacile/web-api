// <copyright file="IntrastatDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>An INTRASTAT declaration of a period ("intrastat_declarations").</summary>
public sealed class IntrastatDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the flow, see <see cref="IntrastatFlows"/>.</summary>
    public string Flow { get; set; } = IntrastatFlows.Sales;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the periodicity, see <see cref="IntrastatPeriodicities"/>.</summary>
    public string Periodicity { get; set; } = IntrastatPeriodicities.Monthly;

    /// <summary>Gets or sets the month or quarter.</summary>
    public int Period { get; set; }

    /// <summary>Gets or sets the progressive number of the declaration of the company.</summary>
    public int ReferenceNumber { get; set; }

    /// <summary>Gets or sets the content code.</summary>
    public int ContentCode { get; set; }

    /// <summary>Gets or sets the special case code.</summary>
    public int SpecialCaseCode { get; set; }

    /// <summary>Gets or sets the VAT number of the obligated party.</summary>
    public string? ObligatedVatNumber { get; set; }

    /// <summary>Gets or sets the VAT number of the delegate.</summary>
    public string? DelegateVatNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether the declaration carries statistical data.</summary>
    public bool IncludesStatisticalData { get; set; }

    /// <summary>Gets or sets a value indicating whether the annual flows are above 20 million euro.</summary>
    public bool HasAnnualFlowsAbove20Million { get; set; }

    /// <summary>Gets or sets the status, see <see cref="IntrastatDeclarationStatuses"/>.</summary>
    public string Status { get; set; } = IntrastatDeclarationStatuses.Draft;

    /// <summary>Gets or sets when the declaration was validated.</summary>
    public DateTime? ValidatedAt { get; set; }

    /// <summary>Gets or sets when the declaration was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the protocol number of the customs agency.</summary>
    public string? ProtocolNumber { get; set; }

    /// <summary>Gets or sets the user who submitted the declaration.</summary>
    public Guid? SubmittedBy { get; set; }

    /// <summary>Gets or sets the report of the generation, as JSON.</summary>
    public string? GenerationReport { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the name of the last exported file.</summary>
    public string? LastExportFileName { get; set; }

    /// <summary>Gets or sets when the declaration was last exported.</summary>
    public DateTime? LastExportedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
