// <copyright file="PagoPaSplitKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The kinds of beneficiary a payment is split between.</summary>
public static class PagoPaSplitKinds
{
    /// <summary>The creditor of the payment.</summary>
    public const string Primary = "primary";

    /// <summary>A second beneficiary.</summary>
    public const string Secondary = "secondary";

    /// <summary>The environmental province tax (TEFA).</summary>
    public const string Tefa = "tefa";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Primary, Secondary, Tefa];
}
