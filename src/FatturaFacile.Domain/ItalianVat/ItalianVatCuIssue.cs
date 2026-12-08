// <copyright file="ItalianVatCuIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// One reason why a certification, or the telematic file, does not validate.
/// </summary>
/// <param name="Code">The stable code.</param>
/// <param name="Params">The values of the message.</param>
public sealed record ItalianVatCuIssue(string Code, IReadOnlyDictionary<string, object> Params)
{
    /// <summary>Creates an issue.</summary>
    /// <param name="code">The code.</param>
    /// <param name="values">The values of the message.</param>
    /// <returns>The issue.</returns>
    public static ItalianVatCuIssue Of(string code, params (string Key, object Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return new ItalianVatCuIssue(code, values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal));
    }
}
