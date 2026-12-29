// <copyright file="MemberFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The values of a person. A missing value is left as it is, an empty text clears it.</summary>
/// <param name="ContactId">An existing contact, only when registering.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Status">Candidate, active, inactive or ceased.</param>
/// <param name="FamilyId">The family.</param>
/// <param name="JoinedOn">When the person joined.</param>
/// <param name="LeftOn">When the person left.</param>
/// <param name="BirthDate">The date of birth, yyyy-MM-dd.</param>
/// <param name="BirthPlace">The place of birth.</param>
/// <param name="Gender">The gender.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="IdentityDocument">The identity document.</param>
/// <param name="HealthNotes">The health notes.</param>
/// <param name="Allergies">The allergies.</param>
/// <param name="EmergencyContact">Who to call.</param>
/// <param name="InternalNotes">The internal notes.</param>
/// <param name="CustomFields">The configured fields.</param>
public sealed record MemberFields(
    [property: JsonPropertyName("contact_id")] Guid? ContactId = null,
    [property: JsonPropertyName("first_name")] string? FirstName = null,
    [property: JsonPropertyName("last_name")] string? LastName = null,
    [property: JsonPropertyName("company_name")] string? CompanyName = null,
    [property: JsonPropertyName("email")] string? Email = null,
    [property: JsonPropertyName("phone")] string? Phone = null,
    [property: JsonPropertyName("status")] string? Status = null,
    [property: JsonPropertyName("family_id")] string? FamilyId = null,
    [property: JsonPropertyName("joined_on")] string? JoinedOn = null,
    [property: JsonPropertyName("left_on")] string? LeftOn = null,
    [property: JsonPropertyName("birth_date")] string? BirthDate = null,
    [property: JsonPropertyName("birth_place")] string? BirthPlace = null,
    [property: JsonPropertyName("gender")] string? Gender = null,
    [property: JsonPropertyName("tax_code")] string? TaxCode = null,
    [property: JsonPropertyName("identity_document")] string? IdentityDocument = null,
    [property: JsonPropertyName("health_notes")] string? HealthNotes = null,
    [property: JsonPropertyName("allergies")] string? Allergies = null,
    [property: JsonPropertyName("emergency_contact")] string? EmergencyContact = null,
    [property: JsonPropertyName("internal_notes")] string? InternalNotes = null,
    [property: JsonPropertyName("custom_fields")] IReadOnlyDictionary<string, JsonElement>? CustomFields = null);
