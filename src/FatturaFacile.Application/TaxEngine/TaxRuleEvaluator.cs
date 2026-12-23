// <copyright file="TaxRuleEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Walks the decision matrix in order and returns the first rule whose criteria all hold.</summary>
public static class TaxRuleEvaluator
{
    /// <summary>The highest import tax of a low-value consignment in francs (Art. 7 para. 3 lit. b MWSTG).</summary>
    private const decimal LowValueConsignmentTaxChf = 5m;

    /// <summary>Evaluates the matrix.</summary>
    /// <param name="input">The line.</param>
    /// <param name="rules">The active rules in order.</param>
    /// <param name="thresholds">The thresholds on the supply date.</param>
    /// <param name="language">The language of the rule names.</param>
    /// <returns>The match, or <see langword="null"/> when no rule holds.</returns>
    public static TaxRuleMatch? Evaluate(TaxDeterminationInput input, IReadOnlyList<TaxEngineRule> rules, TaxThresholdsDto thresholds, string language)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(thresholds);
        var trace = new List<TaxTraceStepDto>();
        foreach (var rule in rules)
        {
            var criteria = Criteria(rule, input, thresholds);
            var matched = criteria.TrueForAll(c => c.Passed);
            var name = TaxTexts.Pick(TaxTexts.Map(rule.Names), language) ?? rule.Key;
            trace.Add(new TaxTraceStepDto(rule.Id, rule.Key, rule.Priority, name, matched, criteria));
            if (matched)
            {
                return new TaxRuleMatch(rule, trace);
            }
        }

        return null;
    }

    private static List<TaxTraceCriterionDto> Criteria(TaxEngineRule rule, TaxDeterminationInput input, TaxThresholdsDto thresholds)
    {
        var criteria = new List<TaxTraceCriterionDto>
        {
            new("seller_fiscal_country", rule.SellerCountry, input.SellerCountry, EuMemberStates.Matches(rule.SellerCountry, input.SellerCountry)),
            new("ship_from_country", rule.ShipFromCountry, input.ShipFromCountry, EuMemberStates.Matches(rule.ShipFromCountry, input.ShipFromCountry)),
            new("ship_to_country", rule.ShipToCountry, input.ShipToCountry, EuMemberStates.Matches(rule.ShipToCountry, input.ShipToCountry, input.SellerCountry)),
        };

        if (rule.BuyerType is { } buyer)
        {
            criteria.Add(new("buyer_type", buyer, input.BuyerType, string.Equals(buyer, input.BuyerType, StringComparison.Ordinal)));
        }

        if (rule.ProductGroup is { } group)
        {
            criteria.Add(new("product_tax_group", group, input.ProductGroup, string.Equals(group, input.ProductGroup, StringComparison.Ordinal)));
        }

        AddFlag(criteria, "valid_vies", rule.RequiresValidVies, input.HasValidVies);
        AddFlag(criteria, "oss_threshold_exceeded", rule.RequiresOssExceeded, thresholds.OssThresholdExceeded);
        AddFlag(criteria, "ch_mail_order_threshold_exceeded", rule.RequiresMailOrderExceeded, thresholds.MailOrderThresholdExceeded);

        if (rule.MaxConsignmentValueEur is { } max)
        {
            var passed = input.ConsignmentValueEur is { } value && value <= max;
            criteria.Add(new("consignment_value_eur", "<= " + Amount(max), input.ConsignmentValueEur is { } actual ? Amount(actual) : "n/a", passed));
        }

        if (string.Equals(rule.Regime, TaxRegimes.ChMailOrder, StringComparison.Ordinal))
        {
            var tax = input.ConsignmentTaxChf;
            criteria.Add(new("consignment_tax_chf", "<= " + Amount(LowValueConsignmentTaxChf), tax is { } actual ? Amount(actual) : "n/a", tax is not { } due || due <= LowValueConsignmentTaxChf));
        }

        return criteria;
    }

    private static void AddFlag(List<TaxTraceCriterionDto> criteria, string name, bool? required, bool actual)
    {
        if (required is { } expected)
        {
            criteria.Add(new(name, expected ? "true" : "false", actual ? "true" : "false", expected == actual));
        }
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
