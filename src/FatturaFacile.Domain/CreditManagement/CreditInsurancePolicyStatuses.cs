// <copyright file="CreditInsurancePolicyStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a credit insurance policy.</summary>
public static class CreditInsurancePolicyStatuses
{
    /// <summary>The policy is valid while its period lasts.</summary>
    public const string Active = "active";

    /// <summary>The policy was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Cancelled];
}
