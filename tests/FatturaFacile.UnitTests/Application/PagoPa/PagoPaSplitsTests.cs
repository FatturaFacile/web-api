// <copyright file="PagoPaSplitsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>How a payment goes to the beneficiaries of its split rules.</summary>
public sealed class PagoPaSplitsTests
{
    private const string Iban = "IT60X0542811101000000123456";
    private const string Other = "IT02L1234512345123456789012";

    /// <summary>Percentages, fixed amounts and a beneficiary that takes the rest add up to the total.</summary>
    [Fact]
    public void Shares_CombinePercentagesFixedAmountsAndTheRest()
    {
        var rules = new[]
        {
            new PagoPaSplitRule(Iban, "Main", PagoPaSplitKinds.Primary, Percentage: null, AmountCents: null),
            new PagoPaSplitRule(Other, "Tax", PagoPaSplitKinds.Tefa, 5m, AmountCents: null),
            new PagoPaSplitRule(Other, "Fee", PagoPaSplitKinds.Secondary, Percentage: null, 150),
        };

        var shares = PagoPaSplits.Shares(rules, 10_000);

        Assert.Equal([9350L, 500L, 150L], shares);
    }

    /// <summary>Without rules there is nothing to share.</summary>
    [Fact]
    public void Shares_AreEmptyWithoutRules()
        => Assert.Empty(PagoPaSplits.Shares([], 100));

    /// <summary>Rules that leave something over, take too much, or leave the rest to two beneficiaries are refused.</summary>
    [Fact]
    public void Shares_RefuseRulesThatDoNotAddUp()
    {
        var leftOver = new[] { new PagoPaSplitRule(Iban, null, PagoPaSplitKinds.Primary, 60m, AmountCents: null) };
        var tooMuch = new[]
        {
            new PagoPaSplitRule(Iban, null, PagoPaSplitKinds.Primary, Percentage: null, 900),
            new PagoPaSplitRule(Other, null, PagoPaSplitKinds.Secondary, Percentage: null, AmountCents: null),
        };
        var twoRests = new[]
        {
            new PagoPaSplitRule(Iban, null, PagoPaSplitKinds.Primary, Percentage: null, AmountCents: null),
            new PagoPaSplitRule(Other, null, PagoPaSplitKinds.Secondary, Percentage: null, AmountCents: null),
        };

        Assert.True(Assert.Throws<RequestValidationException>(() => PagoPaSplits.Shares(leftOver, 1000)).Errors.ContainsKey("splits"));
        Assert.True(Assert.Throws<RequestValidationException>(() => PagoPaSplits.Shares(tooMuch, 800)).Errors.ContainsKey("splits"));
        Assert.True(Assert.Throws<RequestValidationException>(() => PagoPaSplits.Shares(twoRests, 1000)).Errors.ContainsKey("splits"));
    }

    /// <summary>A payment goes to the default IBAN when there are no rules, and nowhere when there is no IBAN either.</summary>
    [Fact]
    public void Lines_UseTheDefaultIbanWithoutRules()
    {
        var withIban = PagoPaSplits.Lines([], [], Iban, 500, 500);
        var withoutIban = PagoPaSplits.Lines([], [], defaultIban: " ", 500, 500);

        var line = Assert.Single(withIban);
        Assert.Equal(Iban, line.Iban);
        Assert.Equal(PagoPaSplitKinds.Primary, line.Kind);
        Assert.Equal(500, line.AmountCents);
        Assert.Empty(withoutIban);
    }

    /// <summary>An installment takes its part of every share, and the cents that are left go to the largest remainders.</summary>
    [Fact]
    public void Lines_ShareAnInstallmentProportionally()
    {
        var rules = new[]
        {
            new PagoPaSplitRule(Iban, "Main", PagoPaSplitKinds.Primary, 50m, AmountCents: null),
            new PagoPaSplitRule(Other, "Second", PagoPaSplitKinds.Secondary, 50m, AmountCents: null),
        };
        var shares = PagoPaSplits.Shares(rules, 1000);

        var whole = PagoPaSplits.Lines(rules, shares, defaultIban: null, 1000, 1000);
        var part = PagoPaSplits.Lines(rules, shares, defaultIban: null, 333, 1000);
        var tiny = PagoPaSplits.Lines(rules, shares, defaultIban: null, 1, 1000);

        Assert.Equal(1000, whole.Sum(l => l.AmountCents));
        Assert.Equal([167L, 166L], part.Select(l => l.AmountCents));
        Assert.Equal(1, Assert.Single(tiny).AmountCents);
    }

    /// <summary>A request item becomes a rule, and the rules are stored as JSON and read back.</summary>
    [Fact]
    public void Rules_AreNormalizedAndStoredAsJson()
    {
        var input = new PagoPaSplitInput(
            new Optional<string?>(Iban),
            new Optional<string?>("Label"),
            new Optional<string?>(PagoPaSplitKinds.Tefa),
            new Optional<decimal?>(2.5m),
            new Optional<decimal?>(1200m));

        var rule = PagoPaSplits.Normalize(input);
        var json = PagoPaSplitJson.Write<PagoPaSplitRule>([rule]);
        var again = Assert.Single(PagoPaSplitJson.Rules(json));

        Assert.Equal(1200, rule.AmountCents);
        Assert.Equal(rule, again);
        Assert.Contains("\"amount_cents\":1200", json, StringComparison.Ordinal);
        Assert.Null(PagoPaSplitJson.Write(Array.Empty<PagoPaSplitRule>()));
        Assert.Empty(PagoPaSplitJson.Rules(null));
        Assert.Empty(PagoPaSplitJson.Rules("null"));
        Assert.Empty(PagoPaSplitJson.Transfers(" "));
        Assert.Throws<ArgumentNullException>(() => PagoPaSplits.Normalize(null!));
        Assert.Throws<ArgumentNullException>(() => PagoPaSplitJson.Write<PagoPaSplitRule>(null!));
    }

    /// <summary>The path of a webhook is built from its slug.</summary>
    [Fact]
    public void Webhook_PathIsBuiltFromTheSlug()
    {
        Assert.Equal("/api/v1/webhooks/pagopa/abc", PagoPaWebhooks.PathOf("abc"));
        Assert.Equal(40, PagoPaConfigStore.NewSlug().Length);
    }
}
