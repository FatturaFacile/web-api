// <copyright file="PrivacySubjectTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The kinds of data subject a request can refer to.
/// </summary>
public static class PrivacySubjectTypes
{
    /// <summary>
    /// A customer or supplier contact.
    /// </summary>
    public const string Contact = "contact";

    /// <summary>
    /// An employee.
    /// </summary>
    public const string Employee = "employee";

    /// <summary>
    /// Gets every subject type known to the privacy register.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Contact, Employee, "lead", "user", "member", "child", "visitor", "applicant"];

    /// <summary>
    /// Gets the subject types of the portable dossier.
    /// </summary>
    public static IReadOnlyList<string> Portable { get; } = [Contact, Employee];
}
