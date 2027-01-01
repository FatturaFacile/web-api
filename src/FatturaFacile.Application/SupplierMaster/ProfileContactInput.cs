// <copyright file="ProfileContactInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A contact of the master data form.</summary>
public sealed record ProfileContactInput
{
    /// <summary>Gets the contact type.</summary>
    public string? ContactType { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the email.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the phone.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the job title.</summary>
    public string? JobTitle { get; init; }

    /// <summary>Gets a value indicating whether this is the main contact.</summary>
    public bool IsPrimary { get; init; }
}
