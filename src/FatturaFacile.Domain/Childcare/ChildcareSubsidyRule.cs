// <copyright file="ChildcareSubsidyRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A cantonal subsidy rule entered by the kindergarten (table "cc_subsidy_rules"), applied only once verified.</summary>
public sealed class ChildcareSubsidyRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the canton.</summary>
    public string Canton { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the method (see <see cref="ChildcareSubsidyMethods"/>).</summary>
    public string Method { get; set; } = ChildcareSubsidyMethods.FixedPerDay;

    /// <summary>Gets or sets the parameters of the method as JSON.</summary>
    public string ParametersJson { get; set; } = "{}";

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the official source.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets when it was checked against the source.</summary>
    public DateTime? VerifiedAt { get; set; }

    /// <summary>Gets or sets who checked it.</summary>
    public Guid? VerifiedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
