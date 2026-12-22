// <copyright file="AssociationMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A person registered in the association registry ("assoc_members"), linked to a CRM contact.
/// </summary>
public sealed class AssociationMember : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the linked CRM contact identifier.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the optional family group identifier.</summary>
    public Guid? FamilyId { get; set; }

    /// <summary>Gets or sets the member status ("active", "inactive", "suspended", "ceased").</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the date the member joined.</summary>
    public DateOnly? JoinedOn { get; set; }

    /// <summary>Gets or sets the date the member left.</summary>
    public DateOnly? LeftOn { get; set; }

    /// <summary>Gets or sets the birth date (ISO yyyy-MM-dd).</summary>
    public string? BirthDate { get; set; }

    /// <summary>Gets or sets the birth place.</summary>
    public string? BirthPlace { get; set; }

    /// <summary>Gets or sets the gender.</summary>
    public string? Gender { get; set; }

    /// <summary>Gets or sets the tax code (codice fiscale / SSN).</summary>
    public string? TaxCode { get; set; }

    /// <summary>Gets or sets the blind index hash of the tax code.</summary>
    public string? TaxCodeHash { get; set; }

    /// <summary>Gets or sets the identity document details.</summary>
    public string? IdentityDocument { get; set; }

    /// <summary>Gets or sets optional health notes.</summary>
    public string? HealthNotes { get; set; }

    /// <summary>Gets or sets optional allergies.</summary>
    public string? Allergies { get; set; }

    /// <summary>Gets or sets emergency contact details.</summary>
    public string? EmergencyContact { get; set; }

    /// <summary>Gets or sets serialized custom field values (JSON object).</summary>
    public string? CustomFieldsJson { get; set; }

    /// <summary>Gets or sets internal staff notes.</summary>
    public string? InternalNotes { get; set; }

    /// <summary>
    /// Determines whether the member is a minor (under 18 years old) on the given date.
    /// </summary>
    /// <param name="today">The reference date.</param>
    /// <returns><see langword="true"/> when a valid birth date indicates age under 18.</returns>
    public bool IsMinor(DateOnly today) =>
        !string.IsNullOrWhiteSpace(BirthDate)
        && DateOnly.TryParse(BirthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob)
        && dob.AddYears(18) > today;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
