// <copyright file="StampAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The stamp duty of an instrument: the rate, the statutory amount, what was declared and whether it is enough.
/// </summary>
/// <param name="Country">The country the rule was looked up for.</param>
/// <param name="RatePerMille">The rate per mille.</param>
/// <param name="RoundingUnit">The block the duty is charged on.</param>
/// <param name="Expected">The statutory duty.</param>
/// <param name="Declared">The declared duty.</param>
/// <param name="Status">The compliance status.</param>
/// <param name="Shortfall">What is missing.</param>
/// <param name="RuleId">The rule used.</param>
public sealed record StampAssessment(
    string Country,
    decimal RatePerMille,
    decimal RoundingUnit,
    decimal Expected,
    decimal? Declared,
    string Status,
    decimal Shortfall,
    Guid? RuleId);
