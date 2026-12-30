// <copyright file="MemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>A person of the registry as the staff sees it.</summary>
/// <param name="Id">The person.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="FamilyId">The family.</param>
/// <param name="Status">The status.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="JoinedOn">When the person joined.</param>
/// <param name="LeftOn">When the person left.</param>
/// <param name="IsMinor">Whether the person is a minor.</param>
/// <param name="BirthDate">The date of birth.</param>
/// <param name="BirthPlace">The place of birth.</param>
/// <param name="Gender">The gender.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="CustomFields">The configured fields.</param>
public sealed record MemberDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("contact_id")] Guid ContactId,
    [property: JsonPropertyName("family_id")] Guid? FamilyId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    [property: JsonPropertyName("company_name")] string? CompanyName,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("joined_on")] DateOnly? JoinedOn,
    [property: JsonPropertyName("left_on")] DateOnly? LeftOn,
    [property: JsonPropertyName("is_minor")] bool IsMinor,
    [property: JsonPropertyName("birth_date")] string? BirthDate,
    [property: JsonPropertyName("birth_place")] string? BirthPlace,
    [property: JsonPropertyName("gender")] string? Gender,
    [property: JsonPropertyName("tax_code")] string? TaxCode,
    [property: JsonPropertyName("custom_fields")] IReadOnlyDictionary<string, JsonElement> CustomFields)
{
    /// <summary>Gets the identity document, for those who manage the registry.</summary>
    [JsonPropertyName("identity_document")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IdentityDocument { get; init; }

    /// <summary>Gets the internal notes, for those who manage the registry.</summary>
    [JsonPropertyName("internal_notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InternalNotes { get; init; }

    /// <summary>Gets the emergency contact, for those who manage the registry.</summary>
    [JsonPropertyName("emergency_contact")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EmergencyContact { get; init; }

    /// <summary>Gets the health notes, with the health capability.</summary>
    [JsonPropertyName("health_notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HealthNotes { get; init; }

    /// <summary>Gets the allergies, with the health capability.</summary>
    [JsonPropertyName("allergies")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Allergies { get; init; }

    /// <summary>Gets the registry types over the years.</summary>
    [JsonPropertyName("registry_assignments")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<MemberRegistryAssignmentDto>? RegistryAssignments { get; init; }

    /// <summary>Gets the offices.</summary>
    [JsonPropertyName("social_roles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<MemberSocialRoleDto>? SocialRoles { get; init; }

    /// <summary>Gets the memberships.</summary>
    [JsonPropertyName("memberships")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<MemberMembershipDto>? Memberships { get; init; }
}
