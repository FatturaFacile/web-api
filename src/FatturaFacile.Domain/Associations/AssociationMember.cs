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
    /// <summary>Gets or sets the voting right of the person; the membership type applies when not set.</summary>
    public bool? VotingRights { get; set; }

    /// <summary>Gets or sets a value indicating whether the person heads the household.</summary>
    public bool IsHouseholdHead { get; set; }

    /// <summary>Gets or sets since when the processing of the person is restricted (UTC).</summary>
    public DateTime? ProcessingRestrictedAt { get; set; }

    /// <summary>Gets or sets when the identity of the person was anonymized (UTC).</summary>
    public DateTime? ErasedAt { get; set; }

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

    /// <summary>Gets or sets the protected birth date (ISO yyyy-MM-dd).</summary>
    public string? BirthDateProtected { get; set; }

    /// <summary>Gets or sets the protected birth place.</summary>
    public string? BirthPlaceProtected { get; set; }

    /// <summary>Gets or sets the protected gender.</summary>
    public string? GenderProtected { get; set; }

    /// <summary>Gets or sets the protected tax code (codice fiscale / SSN).</summary>
    public string? TaxCodeProtected { get; set; }

    /// <summary>Gets or sets the blind index hash of the tax code.</summary>
    public string? TaxCodeHash { get; set; }

    /// <summary>Gets or sets the protected identity document details.</summary>
    public string? IdentityDocumentProtected { get; set; }

    /// <summary>Gets or sets the protected health notes.</summary>
    public string? HealthNotesProtected { get; set; }

    /// <summary>Gets or sets the protected allergies.</summary>
    public string? AllergiesProtected { get; set; }

    /// <summary>Gets or sets the protected emergency contact details.</summary>
    public string? EmergencyContactProtected { get; set; }

    /// <summary>Gets or sets the protected custom field values (JSON object).</summary>
    public string? CustomFieldsProtected { get; set; }

    /// <summary>Gets or sets the protected internal staff notes.</summary>
    public string? InternalNotesProtected { get; set; }

    /// <summary>
    /// Determines whether a birth date is that of a minor (under 18 years old) on the given date.
    /// </summary>
    /// <param name="birthDate">The plain birth date (ISO yyyy-MM-dd).</param>
    /// <param name="today">The reference date.</param>
    /// <returns><see langword="true"/> when a valid birth date indicates age under 18.</returns>
    public static bool IsMinorBirthDate(string? birthDate, DateOnly today) =>
        !string.IsNullOrWhiteSpace(birthDate)
        && DateOnly.TryParse(birthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob)
        && dob.AddYears(18) > today;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
