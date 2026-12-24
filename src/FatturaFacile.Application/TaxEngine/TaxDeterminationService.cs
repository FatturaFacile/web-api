// <copyright file="TaxDeterminationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.TaxEngine;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Determines the VAT treatment of a line: runs the decision matrix under the thresholds on the supply date, allocates the amount over the rate
/// intervals and applies the national strategy. A supply that crosses a threshold already falls under the regime.
/// </summary>
/// <param name="reference">The codes and rules.</param>
/// <param name="tracker">The thresholds.</param>
/// <param name="converter">The currency converter.</param>
/// <param name="strategies">The national strategies in order.</param>
/// <param name="translator">The translator.</param>
public sealed class TaxDeterminationService(
    TaxReferenceReader reference,
    TaxThresholdTracker tracker,
    TaxCurrencyConverter converter,
    IEnumerable<ICrossBorderTaxStrategy> strategies,
    ITranslator translator)
{
    private static readonly string[] Reducible = [TaxCategories.Reduced, TaxCategories.HotelSpecial];

    /// <summary>Gets the locale of the request.</summary>
    /// <returns>The locale.</returns>
    public static LocaleCode RequestLocale() => LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;

    /// <summary>Determines the treatment of a line.</summary>
    /// <param name="input">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The treatment.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">No rule, code or rate fits the line.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The decision matrix is empty.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">A VAT code is missing.</exception>
    public Task<TaxDeterminationDto> DetermineAsync(TaxDeterminationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return DetermineCoreAsync(input, cancellationToken);
    }

    private static TaxCodeData FixedRateCode(TaxCodeData? fixedCode) => fixedCode ?? throw TaxEngineErrors.RuleWithoutVatCode();

    private static TaxVatCodeDto CodeDto(TaxCodeData code, string language) => new(code.Code, code.Name(language), code.Country, code.Category);

    private static TaxCodeData CodeForCountry(IReadOnlyDictionary<string, TaxCodeData> codes, string country, string productGroup, List<string> notes)
    {
        var category = CategoryOf(productGroup, country);
        var code = Preferred(codes, country, category);
        if (code is null && Reducible.Contains(category, StringComparer.Ordinal))
        {
            code = Preferred(codes, country, TaxCategories.Standard);
            notes.Add("category_fallback_standard");
        }

        return code ?? throw TaxEngineErrors.NoVatCodeForCountry();
    }

    private static TaxCodeData? Preferred(IReadOnlyDictionary<string, TaxCodeData> codes, string country, string category) =>
        codes.Values
            .Where(c => string.Equals(c.Country, country, StringComparison.Ordinal) && string.Equals(c.Category, category, StringComparison.Ordinal))
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Code, StringComparer.Ordinal)
            .FirstOrDefault();

    private static string CategoryOf(string productGroup, string country) => productGroup switch
    {
        TaxProductGroups.FoodBooksReduced => TaxCategories.Reduced,
        TaxProductGroups.HotelAccommodation => string.Equals(country, "CH", StringComparison.Ordinal) ? TaxCategories.HotelSpecial : TaxCategories.Reduced,
        TaxProductGroups.ExemptServices => TaxCategories.Exempt,
        _ => TaxCategories.Standard,
    };

    private async Task<TaxDeterminationDto> DetermineCoreAsync(TaxDeterminationInput input, CancellationToken cancellationToken)
    {
        var locale = RequestLocale();
        var language = locale.Language;
        var thresholds = await ThresholdsAsync(input, cancellationToken).ConfigureAwait(false);
        var rules = await reference.RulesAsync(cancellationToken).ConfigureAwait(false);
        if (rules.Count == 0)
        {
            throw TaxEngineErrors.DecisionMatrixEmpty();
        }

        var match = TaxRuleEvaluator.Evaluate(input, rules, thresholds, language) ?? throw TaxEngineErrors.NoRuleMatched();
        var rule = match.Rule;
        var codes = await reference.CodesAsync(cancellationToken).ConfigureAwait(false);
        var fixedCode = rule.VatCode is null ? null : codes.GetValueOrDefault(rule.VatCode) ?? throw TaxEngineErrors.VatCodeNotFound();
        var notes = new List<string>();
        var destination = string.Equals(rule.RateResolution, TaxRateResolutions.SellerCountry, StringComparison.Ordinal) ? input.SellerCountry : input.ShipToCountry;
        var rateCode = string.Equals(rule.RateResolution, TaxRateResolutions.Fixed, StringComparison.Ordinal)
            ? FixedRateCode(fixedCode)
            : CodeForCountry(codes, destination, input.ProductGroup, notes);

        var proRata = ProRataSplitCalculator.Split(rateCode, input.PeriodStart, input.PeriodEnd, input.NetAmount, input.Currency, input.AllocationMethod);
        if (proRata.IsProRataSplit)
        {
            notes.Add("pro_rata_split");
        }

        var documentCode = fixedCode ?? rateCode;
        var fixedInterval = fixedCode?.IntervalAt(input.PeriodStart);
        var first = proRata.Lines[0];
        var natura = fixedInterval?.SdiNaturaCode ?? first.SdiNaturaCodeIt;
        var estv = first.EstvFormCodeCh ?? fixedInterval?.EstvFormCode;
        var regime = rule.Regime ?? TaxRegimes.None;
        var ruleFlags = TaxTexts.List(rule.Flags);
        var treatment = new TaxTreatment(input, regime, proRata, thresholds, ruleFlags);
        var strategy = strategies.First(s => s.Supports(treatment));
        var refinement = strategy.Refine(treatment);

        var warnings = new List<string>();
        var atSupply = rateCode.IntervalAt(input.PeriodStart);
        var atInvoice = rateCode.IntervalAt(input.InvoiceDate);
        if (atInvoice is not null && atSupply is not null && atInvoice.Id != atSupply.Id)
        {
            warnings.Add("rate_by_invoice_date_differs");
        }

        warnings.AddRange(refinement.Warnings);

        var explanation = (TaxTexts.Pick(TaxTexts.Map(rule.Explanations), language) ?? rule.Key)
            .Replace("{seller}", input.SellerCountry, StringComparison.Ordinal)
            .Replace("{ship_from}", input.ShipFromCountry, StringComparison.Ordinal)
            .Replace("{ship_to}", input.ShipToCountry, StringComparison.Ordinal)
            .Replace("{code}", documentCode.Code, StringComparison.Ordinal)
            .Replace("{rate}", first.RatePercent.ToString("0.000", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{natura}", natura ?? "-", StringComparison.Ordinal)
            .Replace("{estv}", estv ?? "-", StringComparison.Ordinal);
        var wordings = documentCode.Wordings.Count > 0 ? documentCode.Wordings : rateCode.Wordings;
        var documentLanguage = input.DocumentLanguage ?? language;
        var matched = match.Trace[^1];

        return new TaxDeterminationDto(
            new TaxMatchedRuleDto(rule.Id, rule.Key, rule.Priority, matched.RuleName, explanation, regime),
            strategy.Key,
            match.Trace,
            CodeDto(documentCode, language),
            CodeDto(rateCode, language),
            atSupply is null ? null : new TaxRateIntervalDto(atSupply.Id, rateCode.Code, atSupply.ValidFrom, atSupply.ValidTo, atSupply.Rate, atSupply.EstvFormCode, atSupply.SdiNaturaCode),
            natura,
            estv,
            destination,
            new TaxWordingsDto(new TaxWordingDto(language, TaxTexts.Pick(wordings, language)), new TaxWordingDto(documentLanguage, TaxTexts.Pick(wordings, documentLanguage)), wordings),
            [.. ruleFlags.Concat(refinement.Flags).Distinct(StringComparer.Ordinal)],
            await MessagesAsync(warnings, "WARN", locale, cancellationToken).ConfigureAwait(false),
            await MessagesAsync(notes, "NOTE", locale, cancellationToken).ConfigureAwait(false),
            thresholds,
            proRata.IsProRataSplit,
            proRata,
            proRata.Lines,
            new TaxTotalsDto(proRata.TotalNetAmount, proRata.TotalVatAmount, proRata.TotalGrossAmount, input.Currency));
    }

    private async Task<TaxThresholdsDto> ThresholdsAsync(TaxDeterminationInput input, CancellationToken cancellationToken)
    {
        var day = input.PeriodStart;
        decimal pendingEur = 0;
        decimal pendingChf = 0;

        // The supply itself counts toward the threshold it feeds; a currency without a published rate is left out of the count.
        if (TaxThresholdTracker.CountsTowardOss(input.BuyerType, input.ProductGroup, input.SellerCountry, input.ShipToCountry))
        {
            pendingEur = await converter.ToEurAsync(input.NetAmount, input.Currency, day, cancellationToken).ConfigureAwait(false) ?? 0;
        }

        if (TaxThresholdTracker.CountsTowardMailOrder(input.ProductGroup, input.SellerCountry, input.ShipToCountry))
        {
            pendingChf = await converter.ToChfAsync(input.NetAmount, input.Currency, day, cancellationToken).ConfigureAwait(false) ?? 0;
        }

        var state = await tracker.StateAsync(day, pendingEur, pendingChf, cancellationToken).ConfigureAwait(false);
        return state with
        {
            OssThresholdExceeded = input.OssThresholdExceeded ?? state.OssThresholdExceeded,
            MailOrderThresholdExceeded = input.MailOrderThresholdExceeded ?? state.MailOrderThresholdExceeded,
        };
    }

    private async Task<IReadOnlyList<TaxMessageDto>> MessagesAsync(List<string> codes, string family, LocaleCode locale, CancellationToken cancellationToken)
    {
        var messages = new List<TaxMessageDto>();
        foreach (var code in codes)
        {
            var key = "TAXENG." + family + "." + code;
            messages.Add(new TaxMessageDto(code, await translator.TranslateAsync(key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? key));
        }

        return messages;
    }
}
