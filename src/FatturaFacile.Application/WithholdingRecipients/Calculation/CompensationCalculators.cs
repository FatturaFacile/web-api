// <copyright file="CompensationCalculators.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Picks the calculator of a regime and runs it.</summary>
public static class CompensationCalculators
{
    private static readonly Dictionary<string, ICompensationCalculator> ByRegime = new ICompensationCalculator[]
    {
        new AgentCommissionCalculator(),
        new AuthorRoyaltyCalculator(),
        new OccasionalWorkerCalculator(),
        new AmateurSportsCalculator(),
        new SwissDeMinimisCalculator(),
        new SwissForeignArtistCalculator(),
    }.ToDictionary(c => c.Regime, StringComparer.Ordinal);

    /// <summary>Calculates a compensation.</summary>
    /// <param name="input">The facts.</param>
    /// <returns>The result.</returns>
    public static CompensationResult Calculate(CompensationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var result = new CompensationResult
        {
            Currency = RecipientRegimes.Currency(input.Regime),
            Gross = input.Gross,
            TaxableBase = input.Gross,
        };
        ByRegime[input.Regime].Calculate(input, result);
        return result;
    }
}
