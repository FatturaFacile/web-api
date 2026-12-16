// <copyright file="HoldingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The rules of the fields of a securities position (Laravel "SaveHoldingRequest").</summary>
public static class HoldingRules
{
    private const int IsinLength = 12;
    private const int NameMaxLength = 160;
    private const decimal MaxCouponRate = 100m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Required on registration; required when sent on a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, HoldingFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "isin_code", body.IsinCode, presence, int.MaxValue);
        if (body.IsinCode.Value is { } code && code.Length != IsinLength)
        {
            ContractRules.Add(failures, "isin_code", "The isin code field must be 12 characters.");
        }

        ContractRules.Text(failures, "security_name", body.SecurityName, presence, NameMaxLength);
        ContractRules.Text(failures, "issuer_name", body.IssuerName, Presence.Optional, NameMaxLength);
        FxRules.CurrencyCode(failures, "currency", body.Currency, presence);
        ContractRules.OneOf(failures, "asset_class", body.AssetClass, presence, FxAssetClasses.All);
        ContractRules.Amount(failures, "coupon_rate", body.CouponRate, Presence.Optional, min: 0m, max: MaxCouponRate);
        if (body.CouponFrequency.Value is not null)
        {
            ContractRules.OneOf(failures, "coupon_frequency", body.CouponFrequency, Presence.Optional, FxCouponFrequencies.All);
        }

        ClmValidation.NotBefore(failures, "maturity_date", body.MaturityDate.Value, body.PurchaseDate.Value, "purchase_date");
    }
}
