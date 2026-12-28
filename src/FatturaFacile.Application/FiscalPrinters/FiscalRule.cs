// <copyright file="FiscalRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the field errors of the fiscal rules.</summary>
public static class FiscalRule
{
    /// <summary>A broken rule.</summary>
    /// <param name="field">The request field.</param>
    /// <param name="code">The code without the "fiscal_" prefix.</param>
    /// <param name="message">The English message.</param>
    /// <param name="parameters">The values of the message placeholders.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Broken(string field, string code, string message, params (string Name, object? Value)[] parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return new FieldRuleViolationException("fiscal_" + code, field, message, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));
    }
}
