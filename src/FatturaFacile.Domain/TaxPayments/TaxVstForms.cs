// <copyright file="TaxVstForms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The ESTV forms of a declaration.</summary>
public static class TaxVstForms
{
    /// <summary>Form 103, dividends of a corporation.</summary>
    public const string Form103 = "103";

    /// <summary>Form 102.</summary>
    public const string Form102 = "102";

    /// <summary>Gets the accepted forms.</summary>
    public static IReadOnlyList<string> All { get; } = [Form103, Form102];
}
