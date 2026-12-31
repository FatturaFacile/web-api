// <copyright file="VcardInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>The details of a business card.</summary>
public sealed class VcardInput
{
    /// <summary>Gets the first name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Gets the job title.</summary>
    public string? JobTitle { get; init; }

    /// <summary>Gets the company name.</summary>
    public string? Company { get; init; }

    /// <summary>Gets the street and number.</summary>
    public string? Street { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the town.</summary>
    public string? City { get; init; }

    /// <summary>Gets the two-letter country code.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the name of the country in the language of the user, written into the vCard address.</summary>
    public string? CountryName { get; init; }

    /// <summary>Gets the work telephone number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the mobile number.</summary>
    public string? Mobile { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the website.</summary>
    public string? Website { get; init; }
}
