// <copyright file="EnrolmentPerson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>The data of an application.</summary>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="BirthDate">The birth date, yyyy-MM-dd.</param>
/// <param name="BirthPlace">The birth place.</param>
/// <param name="Gender">The gender.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="PrivacyAccepted">Whether the privacy notice was accepted.</param>
/// <param name="Website">The bot trap, must be empty.</param>
/// <param name="GuardianFirstName">The guardian first name.</param>
/// <param name="GuardianLastName">The guardian last name.</param>
/// <param name="GuardianEmail">The guardian email.</param>
/// <param name="GuardianPhone">The guardian phone.</param>
/// <param name="GuardianRelationship">The relationship.</param>
public sealed record EnrolmentPerson(
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("birth_date")] string? BirthDate,
    [property: JsonPropertyName("birth_place")] string? BirthPlace,
    [property: JsonPropertyName("gender")] string? Gender,
    [property: JsonPropertyName("tax_code")] string? TaxCode,
    [property: JsonPropertyName("privacy_accepted")] bool PrivacyAccepted,
    [property: JsonPropertyName("website")] string? Website,
    [property: JsonPropertyName("guardian_first_name")] string? GuardianFirstName,
    [property: JsonPropertyName("guardian_last_name")] string? GuardianLastName,
    [property: JsonPropertyName("guardian_email")] string? GuardianEmail,
    [property: JsonPropertyName("guardian_phone")] string? GuardianPhone,
    [property: JsonPropertyName("guardian_relationship")] string? GuardianRelationship);
