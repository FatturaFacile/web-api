// <copyright file="FxRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>The field rules shared by the requests of the FX hedging module.</summary>
public static class FxRules
{
    /// <summary>Checks a currency code of three letters.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    public static void CurrencyCode(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ContractRules.Text(failures, field, value, presence, 3);
        if (value.Value is not { Length: > 0 } code)
        {
            return;
        }

        if (code.Length < 3)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 3 characters.");
        }
        else if (code.Length == 3 && !code.All(char.IsAsciiLetter))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must only contain letters.");
        }
    }

    /// <summary>Checks that two currency codes sent together differ.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field that must differ.</param>
    /// <param name="other">The name of the other field.</param>
    /// <param name="value">The value of the field.</param>
    /// <param name="otherValue">The value of the other field.</param>
    public static void Different(ICollection<ValidationFailure> failures, string field, string other, Optional<string?> value, Optional<string?> otherValue)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { Length: > 0 } left && otherValue.Value is { Length: > 0 } right && string.Equals(left, right, StringComparison.Ordinal))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field and {ContractRules.Label(other)} must be different.");
        }
    }
}
