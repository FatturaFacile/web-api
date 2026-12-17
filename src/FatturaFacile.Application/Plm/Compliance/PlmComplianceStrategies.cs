// <copyright file="PlmComplianceStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Picks the compliance strategy by code.</summary>
/// <param name="strategies">The strategies.</param>
public sealed class PlmComplianceStrategies(IEnumerable<IPlmRegulatoryComplianceStrategy> strategies)
{
    /// <summary>Finds a strategy.</summary>
    /// <param name="code">The code, the CE, UKCA and Swiss machinery one when empty.</param>
    /// <returns>The strategy.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">No strategy has the code.</exception>
    public IPlmRegulatoryComplianceStrategy Resolve(string? code)
    {
        var wanted = string.IsNullOrEmpty(code) ? CeUkcaMachineryRoHsStrategy.StrategyCode : code;
        return strategies.FirstOrDefault(s => string.Equals(s.Code, wanted, StringComparison.Ordinal)) ?? throw PlmErrors.UnknownStrategy(wanted);
    }
}
