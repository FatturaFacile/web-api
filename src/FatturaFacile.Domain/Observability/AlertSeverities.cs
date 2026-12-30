// <copyright file="AlertSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The severities of an alert.</summary>
public static class AlertSeverities
{
    /// <summary>For information.</summary>
    public const string Info = "info";

    /// <summary>Needs attention.</summary>
    public const string Warning = "warning";

    /// <summary>Needs action now.</summary>
    public const string Critical = "critical";

    /// <summary>The longest severity.</summary>
    public const int MaxLength = 12;

    /// <summary>Gets every severity.</summary>
    public static IReadOnlyList<string> All { get; } = [Info, Warning, Critical];
}
