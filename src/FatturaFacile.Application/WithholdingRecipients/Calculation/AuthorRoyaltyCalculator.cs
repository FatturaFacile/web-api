// <copyright file="AuthorRoyaltyCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients.Calculation;

/// <summary>
/// Copyright, royalties and patents (Art. 53 c. 2 lett. b TUIR): the flat expense deduction is 40% for payees under 35 on the payment
/// date and 25% from 35 on; the withholding is 20% of the remainder. The age comes from the birth date, or from the Codice Fiscale.
/// </summary>
public sealed class AuthorRoyaltyCalculator : ICompensationCalculator
{
    /// <inheritdoc/>
    public string Regime => RecipientRegimes.AuthorRoyalty;

    /// <inheritdoc/>
    public void Calculate(CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        var birthDate = input.BirthDate ?? ItalianFiscalCode.BirthDate(input.TaxCode, input.PaymentDate);
        var young = false;
        if (birthDate is { } born)
        {
            young = born.AddYears(Parameters.RoyaltyYoungAgeLimit) > input.PaymentDate;
        }
        else
        {
            result.Warnings.Add("birth_date_missing");
        }

        result.FlatRateDeduction = CompensationMath.Percent(input.Gross, young ? Parameters.RoyaltyYoungExpensePercent : Parameters.RoyaltyStandardExpensePercent);
        result.TaxableBase = input.Gross - result.FlatRateDeduction;
        result.WithholdingRate = Parameters.RoyaltyWithholdingRate;
        result.Withholding = CompensationMath.Percent(result.TaxableBase, Parameters.RoyaltyWithholdingRate);
        result.NonTaxable = result.FlatRateDeduction;
        result.NonTaxableCode = Parameters.RoyaltyNonTaxableCode;
        result.CuCausal = RecipientRegimes.DefaultCuCausal(Regime);
        result.Notes.Add(young ? "royalty_under_35" : "royalty_35_and_over");
        result.Notes.Add("out_of_vat_scope_art_3_c4_a");
    }
}
