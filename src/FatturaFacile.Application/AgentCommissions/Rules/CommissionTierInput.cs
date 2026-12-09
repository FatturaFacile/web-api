// <copyright file="CommissionTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// A tier of a rule as received.
/// </summary>
/// <param name="ThresholdFrom">The turnover the tier starts at.</param>
/// <param name="ThresholdTo">The turnover the tier ends at; open when <see langword="null"/>.</param>
/// <param name="Rate">The percentage of the tier.</param>
public sealed record CommissionTierInput(decimal? ThresholdFrom, decimal? ThresholdTo, decimal? Rate);
