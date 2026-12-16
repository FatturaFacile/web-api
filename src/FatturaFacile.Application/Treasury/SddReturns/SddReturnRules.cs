// <copyright file="SddReturnRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>What a reason code of a returned direct debit does to the mandate (Laravel "SddReturnProcessor").</summary>
public static class SddReturnRules
{
    /// <summary>Revoke the mandate.</summary>
    public const string Revoke = "revoke";

    /// <summary>Suspend the mandate.</summary>
    public const string Suspend = "suspend";

    /// <summary>The reason a return gets when the bank states none.</summary>
    public const string DefaultReason = "MS03";

    private static readonly FrozenDictionary<string, string> MandateActions = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["MD01"] = Revoke,
        ["AC04"] = Revoke,
        ["MD07"] = Revoke,
        ["AC06"] = Suspend,
        ["AG01"] = Suspend,
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Gets the reason codes with a translated description.</summary>
    public static IReadOnlyList<string> KnownReasons { get; } =
        ["AC01", "AC04", "AC06", "AG01", "AM04", "AM05", "BE05", "FF01", "MD01", "MD02", "MD06", "MD07", "MS02", "MS03", "RC01", "RR01", "SL01"];

    /// <summary>Gets what happens to the mandate for a reason code.</summary>
    /// <param name="code">The reason code, upper case.</param>
    /// <returns><see cref="Revoke"/>, <see cref="Suspend"/> or <see langword="null"/> to leave the mandate alone.</returns>
    public static string? MandateActionOf(string code) => MandateActions.GetValueOrDefault(code);

    /// <summary>Tells whether a text is the shape of a reason code: two letters and two digits.</summary>
    /// <param name="code">The text.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsReasonCode(string? code) =>
        code is { Length: 4 } && code.AsSpan(0, 2).IndexOfAnyExceptInRange('A', 'Z') < 0 && code.AsSpan(2, 2).IndexOfAnyExceptInRange('0', '9') < 0;
}
