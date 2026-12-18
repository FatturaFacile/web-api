// <copyright file="AttComplianceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The outcome of the labour law evaluation of a day.</summary>
public static class AttComplianceStatuses
{
    /// <summary>The day respects the labour law.</summary>
    public const string Compliant = "compliant";

    /// <summary>The day has findings that are not violations.</summary>
    public const string Warning = "warning";

    /// <summary>The day violates the labour law.</summary>
    public const string Violation = "violation";

    /// <summary>Gets the outcomes.</summary>
    public static IReadOnlyList<string> All { get; } = [Compliant, Warning, Violation];
}
