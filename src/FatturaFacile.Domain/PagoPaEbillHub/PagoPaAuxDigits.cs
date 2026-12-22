// <copyright file="PagoPaAuxDigits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The aux digits of a PagoPA payment notice: they say how the notice number is built.</summary>
public static class PagoPaAuxDigits
{
    /// <summary>Aux digit 0: the notice number carries the application code of the creditor.</summary>
    public const string Aux0 = "0";

    /// <summary>Aux digit 1: the notice number carries a 17 digit IUV.</summary>
    public const string Aux1 = "1";

    /// <summary>Aux digit 2: the notice number carries a 17 digit IUV, as aux digit 1.</summary>
    public const string Aux2 = "2";

    /// <summary>Aux digit 3: the notice number carries the segregation code of the creditor.</summary>
    public const string Aux3 = "3";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Aux0, Aux1, Aux2, Aux3];
}
