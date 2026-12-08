// <copyright file="ItalianVatAmountCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Computes the signed amounts of a register line (Laravel "VatRegisterService::amounts"): the VAT must match the base and rate
/// within five cents, an operation without VAT needs its nature, a credit note is negative and the purchases split the VAT in
/// deductible and non-deductible.
/// </summary>
public static class ItalianVatAmountCalculator
{
    private const decimal Tolerance = 0.05m;

    private const decimal Full = 100m;

    /// <summary>
    /// Computes the amounts.
    /// </summary>
    /// <param name="registerType">The register of the sectional.</param>
    /// <param name="documentKind">The resolved document kind.</param>
    /// <param name="input">The document.</param>
    /// <param name="proRataPercentage">The pro-rata in force, when the document asks for it.</param>
    /// <returns>The amounts.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The document breaks a register rule (422).</exception>
    public static ItalianVatAmounts Compute(string registerType, string documentKind, ItalianVatRegisterInput input, int? proRataPercentage)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!ItalianVatVocabulary.DocumentKinds.Contains(documentKind, StringComparer.Ordinal))
        {
            throw ItalianVatRefusals.KindInvalid(documentKind);
        }

        var taxable = ItalianVatMoney.Round2(input.TaxableAmount);
        var rate = ItalianVatMoney.Round2(input.VatRate ?? 0m);
        var expected = ItalianVatMoney.Round2(taxable * rate / Full);
        var vat = input.VatAmount is { } given ? ItalianVatMoney.Round2(given) : expected;
        if (Math.Abs(vat - expected) > Tolerance)
        {
            throw ItalianVatRefusals.VatMismatch(expected, vat);
        }

        var nature = NatureOf(vat, rate, input.VatNature);
        var purchases = string.Equals(registerType, ItalianVatVocabulary.Purchases, StringComparison.Ordinal);
        var (percentage, reason) = purchases ? DeductionOf(input, proRataPercentage) : (Full, null);
        var deductible = ItalianVatMoney.Round2(vat * percentage / Full);
        if (percentage == Full && !string.Equals(reason, ItalianVatVocabulary.ReasonProRata, StringComparison.Ordinal))
        {
            reason = null;
        }

        var sign = string.Equals(documentKind, ItalianVatVocabulary.KindCreditNote, StringComparison.Ordinal) ? -1m : 1m;
        return new ItalianVatAmounts(
            taxable * sign,
            rate,
            vat * sign,
            nature,
            (taxable + vat) * sign,
            percentage,
            purchases ? deductible * sign : 0m,
            purchases ? (vat - deductible) * sign : 0m,
            reason);
    }

    private static string? NatureOf(decimal vat, decimal rate, string? nature) =>
        vat != 0m || rate != 0m ? null : RequireNature(nature);

    private static string RequireNature(string? nature)
    {
        var given = nature ?? throw ItalianVatRefusals.NatureRequired();
        return ItalianVatVocabulary.Natures.Contains(given, StringComparer.Ordinal) ? given : throw ItalianVatRefusals.NatureInvalid(given);
    }

    private static (decimal Percentage, string? Reason) DeductionOf(ItalianVatRegisterInput input, int? proRataPercentage)
    {
        var percentage = Full;
        var reason = input.NonDeductibleReason;
        if (input.DeductionPercentage is { } chosen)
        {
            percentage = ItalianVatMoney.Round2(chosen);
            reason ??= ItalianVatVocabulary.ReasonOther;
        }
        else if (input.ApplyProRata)
        {
            percentage = proRataPercentage ?? Full;
            reason ??= ItalianVatVocabulary.ReasonProRata;
        }

        return percentage is >= 0m and <= Full ? (percentage, reason) : throw ItalianVatRefusals.PercentageInvalid();
    }
}
