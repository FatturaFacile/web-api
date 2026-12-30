// <copyright file="ChildcareChild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A child (table "cc_children"). Names, birth date, health data and the subsidy inputs are stored encrypted.</summary>
public sealed class ChildcareChild : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reference code, the only identification shared outside the module.</summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the group.</summary>
    public Guid? GroupId { get; set; }

    /// <summary>Gets or sets the contact billed.</summary>
    public Guid BillingContactId { get; set; }

    /// <summary>Gets or sets the encrypted first name.</summary>
    public string FirstNameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted last name.</summary>
    public string LastNameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted birth date.</summary>
    public string? BirthDateProtected { get; set; }

    /// <summary>Gets or sets the encrypted allergies.</summary>
    public string? AllergiesProtected { get; set; }

    /// <summary>Gets or sets the encrypted dietary notes.</summary>
    public string? DietaryNotesProtected { get; set; }

    /// <summary>Gets or sets the encrypted health notes.</summary>
    public string? HealthNotesProtected { get; set; }

    /// <summary>Gets or sets the encrypted inputs of the subsidy calculation (JSON).</summary>
    public string? SubsidyInputsProtected { get; set; }

    /// <summary>Gets or sets the canton of the subsidy.</summary>
    public string? SubsidyCanton { get; set; }

    /// <summary>Gets or sets the enrolment (or application) date.</summary>
    public DateOnly EnrolledOn { get; set; }

    /// <summary>Gets or sets the leaving date.</summary>
    public DateOnly? LeftOn { get; set; }

    /// <summary>Gets or sets the status (see <see cref="ChildcareChildStatuses"/>).</summary>
    public string Status { get; set; } = ChildcareChildStatuses.Active;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
