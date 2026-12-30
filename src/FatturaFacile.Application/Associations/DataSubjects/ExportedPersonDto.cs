// <copyright file="ExportedPersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>The identity data of a person, as exported for access and portability.</summary>
public sealed record ExportedPersonDto
{
    /// <summary>Gets the first name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Gets the email.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the phone.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the tax code.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets the birth date.</summary>
    public string? BirthDate { get; init; }

    /// <summary>Gets the birth place.</summary>
    public string? BirthPlace { get; init; }

    /// <summary>Gets the gender.</summary>
    public string? Gender { get; init; }

    /// <summary>Gets the date of joining.</summary>
    public DateOnly? JoinedOn { get; init; }

    /// <summary>Gets the custom field values.</summary>
    public IReadOnlyDictionary<string, JsonElement>? CustomFields { get; init; }

    /// <summary>Gets the health notes, only for who may see health data.</summary>
    public string? HealthNotes { get; init; }

    /// <summary>Gets the allergies, only for who may see health data.</summary>
    public string? Allergies { get; init; }
}
