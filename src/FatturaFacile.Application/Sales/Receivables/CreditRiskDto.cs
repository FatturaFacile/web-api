// <copyright file="CreditRiskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit risk assessment of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Score">The score from 0 to 100.</param>
/// <param name="Rating">"low", "medium", "high" or "critical".</param>
/// <param name="Factors">The factors.</param>
/// <param name="Blocked">Whether the customer is blocked.</param>
public sealed record CreditRiskDto(
    Guid CustomerId,
    int Score,
    string Rating,
    IReadOnlyList<RiskFactorDto> Factors,
    bool Blocked);
