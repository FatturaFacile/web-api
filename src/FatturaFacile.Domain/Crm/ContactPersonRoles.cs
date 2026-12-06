// <copyright file="ContactPersonRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The roles of a person inside a contact company (Laravel "ContactPerson::ROLES").
/// </summary>
public static class ContactPersonRoles
{
    /// <summary>
    /// The owner or managing director.
    /// </summary>
    public const string Owner = "owner";

    /// <summary>
    /// The accounting contact.
    /// </summary>
    public const string Accounting = "accounting";

    /// <summary>
    /// The purchasing contact.
    /// </summary>
    public const string Purchasing = "purchasing";

    /// <summary>
    /// The sales contact.
    /// </summary>
    public const string Sales = "sales";

    /// <summary>
    /// The technical contact.
    /// </summary>
    public const string Technical = "technical";

    /// <summary>
    /// The legal contact.
    /// </summary>
    public const string Legal = "legal";

    /// <summary>
    /// Any other role (the default).
    /// </summary>
    public const string Other = "other";

    private static readonly string[] AllRoles = [Owner, Accounting, Purchasing, Sales, Technical, Legal, Other];

    /// <summary>
    /// Gets every supported role.
    /// </summary>
    public static IReadOnlyList<string> All => AllRoles;

    /// <summary>
    /// Determines whether a role is supported (case-sensitive).
    /// </summary>
    /// <param name="role">The role.</param>
    /// <returns><see langword="true"/> for a supported role.</returns>
    public static bool IsValid(string? role) => role is not null && AllRoles.Contains(role, StringComparer.Ordinal);
}
