// <copyright file="SwissDeMinimisCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Minor wages paid by a Swiss employer: the yearly exemption of Art. 85 OAVS, mandatory from the first franc for culture.</summary>
public sealed class SwissDeMinimisCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.SwissDeMinimis;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result) => AvsContribution.Apply(input, result);
}
