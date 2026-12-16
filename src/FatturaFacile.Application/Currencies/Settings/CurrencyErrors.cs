// <copyright file="CurrencyErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>The refusals of the currency settings and of the foreign currency positions.</summary>
public static class CurrencyErrors
{
    /// <summary>The code of a currency that still carries items or balances.</summary>
    public const string CurrencyInUseCode = "currency_in_use";

    /// <summary>The code of a VAT rate method the country does not allow.</summary>
    public const string VatMethodNotAllowedCode = "currency_vat_method_not_allowed";

    /// <summary>The code of a VAT rate method changed too soon.</summary>
    public const string VatMethodLockedCode = "currency_vat_method_locked";

    /// <summary>The code of an unknown ledger account.</summary>
    public const string AccountNotFoundCode = "currency_account_not_found";

    /// <summary>Builds the refusal of a currency that is still in use.</summary>
    /// <param name="currencies">The currencies.</param>
    /// <returns>The exception.</returns>
    public static ConflictException CurrencyInUse(IReadOnlyList<string> currencies)
    {
        ArgumentNullException.ThrowIfNull(currencies);
        var list = string.Join(", ", currencies);
        return new ConflictException(CurrencyInUseCode, $"The currencies {list} still have open items or balances and cannot be deactivated.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["currencies"] = list });
    }

    /// <summary>Builds the refusal of a VAT rate method the country does not allow.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException VatMethodNotAllowed(string country) =>
        new(VatMethodNotAllowedCode, "vat_rate_method", $"The VAT rate method is not allowed for country {country}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["country"] = country });

    /// <summary>Builds the refusal of a VAT rate method changed too soon.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException VatMethodLocked() =>
        new(VatMethodLockedCode, "A Swiss company keeps its VAT rate method for at least three months.");

    /// <summary>Builds the refusal of an unknown ledger account.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AccountNotFound(string field) =>
        new(AccountNotFoundCode, field, "The ledger account does not exist.");
}
