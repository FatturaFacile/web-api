// <copyright file="PayrollPayTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The ways an employee can be paid.</summary>
public static class PayrollPayTypes
{
    /// <summary>A fixed monthly salary.</summary>
    public const string Monthly = "monthly";

    /// <summary>An hourly wage.</summary>
    public const string Hourly = "hourly";

    /// <summary>Gets every pay type.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Hourly];
}
