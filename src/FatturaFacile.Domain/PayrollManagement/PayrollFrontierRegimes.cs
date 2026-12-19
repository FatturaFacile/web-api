// <copyright file="PayrollFrontierRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The tax position of a worker resident in Italy under the agreement of 23 December 2020.</summary>
public static class PayrollFrontierRegimes
{
    /// <summary>Transitional regime of art. 9: taxed only in Switzerland, tariffs A, B, C and H.</summary>
    public const string Old = "old";

    /// <summary>Art. 3 par. 1: withholding in Switzerland and ordinary taxation in Italy, tariffs R, S, T and U.</summary>
    public const string New = "new";

    /// <summary>Resident in Italy but outside the definition of art. 2 lett. b.</summary>
    public const string NotCovered = "not_covered";

    /// <summary>Gets the regimes a profile may store.</summary>
    public static IReadOnlyList<string> All { get; } = [Old, New, NotCovered];
}
