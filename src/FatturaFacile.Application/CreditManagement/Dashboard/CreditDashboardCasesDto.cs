// <copyright file="CreditDashboardCasesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The collection cases still being worked, on the credit dashboard.</summary>
public sealed record CreditDashboardCasesDto
{
    /// <summary>Gets the number of open cases.</summary>
    public int OpenCount { get; init; }

    /// <summary>Gets the amount outstanding on the open cases.</summary>
    public decimal OutstandingAmount { get; init; }

    /// <summary>Gets the number of cases by status.</summary>
    public IReadOnlyDictionary<string, int> ByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);
}
