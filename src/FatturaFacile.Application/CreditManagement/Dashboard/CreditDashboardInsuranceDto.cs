// <copyright file="CreditDashboardInsuranceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The credit insurance in force, on the credit dashboard.</summary>
public sealed record CreditDashboardInsuranceDto
{
    /// <summary>Gets the number of policies in force today.</summary>
    public int ActivePolicies { get; init; }

    /// <summary>Gets the sum of the covers granted under those policies.</summary>
    public decimal InsuredTotal { get; init; }

    /// <summary>Gets the number of those policies that end within thirty days.</summary>
    [JsonPropertyName("expiring_within_30_days")]
    public int ExpiringWithin30Days { get; init; }
}
