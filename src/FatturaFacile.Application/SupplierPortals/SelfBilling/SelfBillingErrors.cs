// <copyright file="SelfBillingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The broken rules of the self-billing, each with a translated message.</summary>
public static class SelfBillingErrors
{
    /// <summary>A rule is broken.</summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The English message with {name} placeholders.</param>
    /// <param name="values">The values of the placeholders.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException Rule(string code, string message, params (string Name, object? Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var parameters = values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
        return new RequestValidationException(
            "supplier_portal.errors.sb_" + code,
            parameters.Aggregate(message, (text, pair) => text.Replace("{" + pair.Key + "}", Convert.ToString(pair.Value, System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)),
            parameters.Count == 0 ? null : parameters);
    }
}
