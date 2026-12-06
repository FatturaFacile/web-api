// <copyright file="PrivacyBreachSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The severities of a personal data breach and what each one requires.
/// </summary>
public static class PrivacyBreachSeverities
{
    /// <summary>
    /// A breach unlikely to harm the data subjects.
    /// </summary>
    public const string Low = "low";

    /// <summary>
    /// A breach that probably needs the notification of the authority.
    /// </summary>
    public const string Medium = "medium";

    /// <summary>
    /// A breach that needs the notification of the authority and of the data subjects.
    /// </summary>
    public const string High = "high";

    /// <summary>
    /// The most serious breach, handled like <see cref="High"/>.
    /// </summary>
    public const string Critical = "critical";

    /// <summary>
    /// Gets every severity, from the lightest.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Critical];

    /// <summary>
    /// Determines whether a value is a severity.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is one of <see cref="All"/>.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether the supervisory authority has to be notified (medium, high and critical breaches).
    /// </summary>
    /// <param name="severity">The severity.</param>
    /// <returns><see langword="true"/> when the notification is required.</returns>
    public static bool RequiresAuthorityNotification(string severity) =>
        string.Equals(severity, Medium, StringComparison.Ordinal) || RequiresSubjectNotification(severity);

    /// <summary>
    /// Determines whether the data subjects have to be notified (high and critical breaches).
    /// </summary>
    /// <param name="severity">The severity.</param>
    /// <returns><see langword="true"/> when the notification is required.</returns>
    public static bool RequiresSubjectNotification(string severity) =>
        string.Equals(severity, High, StringComparison.Ordinal) || string.Equals(severity, Critical, StringComparison.Ordinal);
}
