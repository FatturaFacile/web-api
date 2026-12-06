// <copyright file="SupplierCostRuleApplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.CostRules;

public sealed class SupplierCostRuleApplierTests
{
    private readonly PurchasesHarness _purchases = new();
    private readonly Guid _supplier = Guid.NewGuid();

    [Fact]
    public async Task Apply_WithoutRules_ChangesNothing()
    {
        var (invoice, lines) = Build("Fuel");

        await new SupplierCostRuleApplier(_purchases.Rules).ApplyAsync(invoice, lines, CancellationToken.None);

        Assert.Null(invoice.CostAccountId);
        Assert.All(lines, l => Assert.Null(l.CostAccountId));
    }

    [Fact]
    public async Task Apply_AKeywordRuleWinsOverTheGenericRuleAndTheLongestKeywordWins()
    {
        var generic = Guid.NewGuid();
        var shortRule = Guid.NewGuid();
        var longRule = Guid.NewGuid();
        _ = _purchases.AddRule(_supplier, keyword: null, generic);
        _ = _purchases.AddRule(_supplier, "fuel", shortRule);
        _ = _purchases.AddRule(_supplier, "diesel fuel", longRule);
        _ = _purchases.AddRule(Guid.NewGuid(), "paper", Guid.NewGuid());
        var (invoice, lines) = Build("DIESEL FUEL station", "Fuel card", "Paper roll");

        await new SupplierCostRuleApplier(_purchases.Rules).ApplyAsync(invoice, lines, CancellationToken.None);

        Assert.Equal([longRule, shortRule, generic], lines.Select(l => l.CostAccountId));
        Assert.All(lines, l => Assert.Equal(PassiveInvoiceStatuses.CostSourceRule, l.CostAccountSource));
        Assert.Equal((generic, PassiveInvoiceStatuses.CostSourceRule), (invoice.CostAccountId, invoice.CostAccountSource));
    }

    [Fact]
    public async Task Apply_WithOnlyKeywordRules_LeavesUnmatchedLinesAndTheInvoiceAlone()
    {
        var account = Guid.NewGuid();
        _ = _purchases.AddRule(_supplier, "fuel", account);
        var (invoice, lines) = Build("Fuel", "Other");

        await new SupplierCostRuleApplier(_purchases.Rules).ApplyAsync(invoice, lines, CancellationToken.None);

        Assert.Equal([account, null], lines.Select(l => l.CostAccountId));
        Assert.Null(invoice.CostAccountId);
    }

    [Fact]
    public void Apply_NullArguments_Throw()
    {
        var applier = new SupplierCostRuleApplier(_purchases.Rules);
        var (invoice, lines) = Build("x");

        Assert.Throws<ArgumentNullException>(() => applier.ApplyAsync(null!, lines, CancellationToken.None).IsCompleted);
        Assert.Throws<ArgumentNullException>(() => applier.ApplyAsync(invoice, null!, CancellationToken.None).IsCompleted);
    }

    private (PassiveInvoice Invoice, List<PassiveInvoiceLine> Lines) Build(params string[] descriptions)
    {
        var invoice = new PassiveInvoice(_supplier, "F-1", new DateOnly(2026, 3, 1));
        var lines = descriptions.Select((text, index) => new PassiveInvoiceLine(invoice.Id, index + 1, text, 1m, 1m, 0m)).ToList();
        return (invoice, lines);
    }
}
