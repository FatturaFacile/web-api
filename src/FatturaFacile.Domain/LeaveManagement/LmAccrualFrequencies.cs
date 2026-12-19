// <copyright file="LmAccrualFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>How often a leave entitlement accrues.</summary>
public static class LmAccrualFrequencies
{
    /// <summary>A twelfth every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>The whole entitlement once a year.</summary>
    public const string Yearly = "yearly";

    /// <summary>No accrual.</summary>
    public const string None = "none";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Yearly, None];
}
