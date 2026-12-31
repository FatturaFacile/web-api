// <copyright file="SwissCashRounding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Swiss cash is rounded to 5 Rappen.</summary>
public static class SwissCashRounding
{
    /// <summary>The step.</summary>
    public const decimal Step = 0.05m;

    /// <summary>Rounds to the nearest 5 Rappen.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount / Step, 0, MidpointRounding.AwayFromZero) * Step;
}
