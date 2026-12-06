// <copyright file="DsarSubjectTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The kinds of data subject of a request or of a consent.
/// </summary>
public static class DsarSubjectTypes
{
    /// <summary>
    /// A customer contact.
    /// </summary>
    public const string CustomerContact = "customer_contact";

    /// <summary>
    /// An employee.
    /// </summary>
    public const string Employee = "employee";

    /// <summary>
    /// A job candidate.
    /// </summary>
    public const string Candidate = "candidate";

    /// <summary>
    /// A commercial lead.
    /// </summary>
    public const string Lead = "lead";

    /// <summary>
    /// A supplier contact.
    /// </summary>
    public const string SupplierContact = "supplier_contact";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [CustomerContact, Employee, Candidate, Lead, SupplierContact];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
