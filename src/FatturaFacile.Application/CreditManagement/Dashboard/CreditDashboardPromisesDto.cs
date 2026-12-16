// <copyright file="CreditDashboardPromisesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The promises to pay not yet kept, on the credit dashboard.</summary>
public sealed record CreditDashboardPromisesDto
{
    /// <summary>Gets the number of pending promises.</summary>
    public int PendingCount { get; init; }

    /// <summary>Gets the amount promised.</summary>
    public decimal PendingAmount { get; init; }

    /// <summary>Gets the number of pending promises whose day has passed.</summary>
    public int PastDueCount { get; init; }
}
