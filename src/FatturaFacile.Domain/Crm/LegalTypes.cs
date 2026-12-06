// <copyright file="LegalTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The legal types of a contact: a company or a natural person.
/// </summary>
public static class LegalTypes
{
    /// <summary>
    /// The company type.
    /// </summary>
    public const string Company = "company";

    /// <summary>
    /// The natural person type.
    /// </summary>
    public const string Person = "person";

    /// <summary>
    /// Determines whether a legal type is supported (case-sensitive).
    /// </summary>
    /// <param name="legalType">The legal type.</param>
    /// <returns><see langword="true"/> for a supported legal type.</returns>
    public static bool IsValid(string? legalType) =>
        string.Equals(legalType, Company, StringComparison.Ordinal) || string.Equals(legalType, Person, StringComparison.Ordinal);
}
