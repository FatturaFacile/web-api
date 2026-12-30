// <copyright file="ICompensationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>Strategy: one tax calculator per regime.</summary>
public interface ICompensationCalculator
{
    /// <summary>Gets the regime of the calculator.</summary>
    public string Regime { get; }

    /// <summary>Fills the figures of the compensation.</summary>
    /// <param name="input">The facts.</param>
    /// <param name="result">The result to fill.</param>
    public void Calculate(CompensationInput input, CompensationResult result);
}
