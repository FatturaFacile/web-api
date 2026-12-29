// <copyright file="GuardianFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>The values of a guardian link, as submitted.</summary>
/// <param name="ContactId">An existing contact.</param>
/// <param name="FirstName">The first name of a new contact.</param>
/// <param name="LastName">The last name of a new contact.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Relationship">The relationship.</param>
/// <param name="IsPrimary">Whether the guardian comes first.</param>
/// <param name="ValidFrom">The first day (yyyy-MM-dd).</param>
/// <param name="ValidTo">The last day (yyyy-MM-dd).</param>
public sealed record GuardianFields(
    [property: JsonPropertyName("contact_id")] string? ContactId,
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("relationship")] string? Relationship,
    [property: JsonPropertyName("is_primary")] bool? IsPrimary,
    [property: JsonPropertyName("valid_from")] string? ValidFrom,
    [property: JsonPropertyName("valid_to")] string? ValidTo);
