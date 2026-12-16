// <copyright file="CreditDashboardDisputesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The open disputes, on the credit dashboard.</summary>
public sealed record CreditDashboardDisputesDto
{
    /// <summary>Gets the number of open disputes.</summary>
    public int OpenCount { get; init; }

    /// <summary>Gets the amount in dispute.</summary>
    public decimal OpenAmount { get; init; }
}
