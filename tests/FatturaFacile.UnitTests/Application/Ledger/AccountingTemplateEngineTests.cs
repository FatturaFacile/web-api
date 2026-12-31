// <copyright file="AccountingTemplateEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountingTemplateEngineTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task PreviewAsync_RejectsNullArguments()
    {
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Engine.PreviewAsync(null!, Input(1m), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Engine.PreviewAsync(template, null!, CancellationToken.None));
    }

    [Fact]
    public async Task PreviewAsync_BuildsTheBalancedLinesOfATaxedTemplate()
    {
        var expense = _harness.AddAccount("6000", type: LedgerAccountTypes.Expense);
        var payable = _harness.AddAccount("2000", type: LedgerAccountTypes.Liability);
        var vat = _harness.AddAccount("2200", type: LedgerAccountTypes.Liability);
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);
        var costCenter = Guid.NewGuid();

        var preview = await _harness.Engine.PreviewAsync(template, Input(100m, 22m, new Dictionary<string, string?>(StringComparer.Ordinal) { ["expense"] = "6000", ["payable"] = payable.Id.ToString() }, costCenter), CancellationToken.None);

        Assert.Equal(("122.0000", "122.0000", "0.0000", true), (preview.TotalDebit, preview.TotalCredit, preview.Difference, preview.IsBalanced));
        Assert.Equal(3, preview.Lines.Count);
        var first = preview.Lines[0];
        Assert.Equal((1, expense.Id, "6000", "Account 6000", "100.0000", "0.0000", "Net", costCenter, 1), (first.LineNumber, first.AccountId, first.AccountCode, first.AccountName, first.DebitAmount, first.CreditAmount, first.Description, first.CostCenterId, first.TemplateLine));
        var second = preview.Lines[1];
        Assert.Equal((2, payable.Id, "0.0000", "122.0000", 2), (second.LineNumber, second.AccountId, second.DebitAmount, second.CreditAmount, second.TemplateLine));
        var third = preview.Lines[2];
        Assert.Equal((vat.Id, "22.0000", 3), (third.AccountId, third.DebitAmount, third.TemplateLine));
    }

    [Fact]
    public async Task PreviewAsync_TruncatesTheNetAndRoundsTheTaxHalfUp()
    {
        AddChart();
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        var preview = await _harness.Engine.PreviewAsync(template, Input(0.00059m, 50m, Bound()), CancellationToken.None);

        Assert.Equal("0.0005", preview.Lines[0].DebitAmount);
        Assert.Equal("0.0003", preview.Lines[2].DebitAmount);
        Assert.Equal("0.0008", preview.Lines[1].CreditAmount);
        Assert.True(preview.IsBalanced);
    }

    [Fact]
    public async Task PreviewAsync_NeedsNoRateWhenTheTemplateDoesNotTax()
    {
        AddChart();
        var template = _harness.AddTemplate("T", _harness.Tenant.Id, withRate: false);

        var preview = await _harness.Engine.PreviewAsync(template, Input(10m, taxRate: null, Bound()), CancellationToken.None);

        Assert.Equal(2, preview.Lines.Count);
        Assert.Equal(("10.0000", "10.0000"), (preview.TotalDebit, preview.TotalCredit));
    }

    [Fact]
    public async Task PreviewAsync_SkipsTheLinesWithoutAnAmount()
    {
        AddChart();
        var template = new AccountingTemplate("NO_TAX");
        template.Apply(LedgerHarness.TemplateValues("NO_TAX", withRate: false) with
        {
            Lines = [new("$expense", "debit", "amount"), new("$payable", "credit", "amount"), new("2200", "credit", "tax")],
        });
        _harness.AccountingTemplates.Items.Add(template);

        var preview = await _harness.Engine.PreviewAsync(template, Input(10m, taxRate: null, Bound()), CancellationToken.None);

        Assert.Equal(2, preview.Lines.Count);
        Assert.Equal([1, 2], preview.Lines.Select(l => l.TemplateLine));
    }

    [Fact]
    public async Task PreviewAsync_ReportsAnUnbalancedTemplateWithoutFailing()
    {
        AddChart();
        var template = new AccountingTemplate("SKEWED");
        template.Apply(LedgerHarness.TemplateValues("SKEWED") with
        {
            Lines = [new("$expense", "debit", "amount"), new("$payable", "credit", "tax")],
        });

        var preview = await _harness.Engine.PreviewAsync(template, Input(100m, 10m, Bound()), CancellationToken.None);

        Assert.Equal(("100.0000", "10.0000", "90.0000", false), (preview.TotalDebit, preview.TotalCredit, preview.Difference, preview.IsBalanced));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.0)]
    [InlineData(0.00001)]
    [InlineData(-5.0)]
    public async Task PreviewAsync_RequiresAPositiveAmount(double? amount)
    {
        AddChart();
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Engine.PreviewAsync(template, Input(amount is null ? null : Math.Round((decimal)amount, 8, MidpointRounding.ToEven), 10m, Bound()), CancellationToken.None));

        Assert.Contains("amount", error.Errors.Keys);
    }

    [Fact]
    public async Task PreviewAsync_RequiresATaxRateWhenTheTemplateTaxes()
    {
        AddChart();
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Engine.PreviewAsync(template, Input(10m, taxRate: null, Bound()), CancellationToken.None));

        Assert.Contains("tax_rate", error.Errors.Keys);
    }

    [Fact]
    public async Task PreviewAsync_ReportsEveryAccountThatIsUnknown()
    {
        _ = _harness.AddAccount("2200", type: LedgerAccountTypes.Liability);
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);
        var given = new Dictionary<string, string?>(StringComparer.Ordinal) { ["expense"] = "9999", ["payable"] = "not-an-account" };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Engine.PreviewAsync(template, Input(10m, 10m, given), CancellationToken.None));

        Assert.Equal(["accounts.expense", "accounts.payable"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task PreviewAsync_ReportsAPlaceholderThatIsNotBound()
    {
        AddChart();
        var template = _harness.AddTemplate("T", _harness.Tenant.Id);

        var withoutAccounts = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Engine.PreviewAsync(template, Input(10m, 10m, accounts: null), CancellationToken.None));
        var blank = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Engine.PreviewAsync(template, Input(10m, 10m, new Dictionary<string, string?>(StringComparer.Ordinal) { ["expense"] = string.Empty, ["payable"] = null }), CancellationToken.None));

        Assert.Equal(["accounts.expense", "accounts.payable"], withoutAccounts.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["accounts.expense", "accounts.payable"], blank.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task PreviewAsync_UsesTheFixedAccountOfALineWithoutBinding()
    {
        AddChart();
        var template = new AccountingTemplate("FIXED");
        template.Apply(LedgerHarness.TemplateValues("FIXED", withRate: false) with
        {
            Parameters = [new AccountingTemplateParameter("amount", "amount")],
            Lines = [new("6000", "debit", "amount"), new("2000", "credit", "amount")],
        });

        var preview = await _harness.Engine.PreviewAsync(template, Input(5m, taxRate: null, accounts: null), CancellationToken.None);

        Assert.Equal(["6000", "2000"], preview.Lines.Select(l => l.AccountCode));
    }

    [Theory]
    [InlineData("1.23456", 4, "1.2345")]
    [InlineData("-1.23456", 2, "-1.23")]
    [InlineData("5", 0, "5")]
    public void Truncate_CutsWithoutRounding(string value, int scale, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            AccountingTemplateEngine.Truncate(decimal.Parse(value, CultureInfo.InvariantCulture), scale));

    private static PreviewAccountingTemplateQuery Input(decimal? amount, decimal? taxRate = null, IReadOnlyDictionary<string, string?>? accounts = null, Guid? costCenter = null) =>
        new(Guid.NewGuid()) { Amount = amount, TaxRate = taxRate, Accounts = accounts, CostCenterId = costCenter };

    private static Dictionary<string, string?> Bound() =>
        new(StringComparer.Ordinal) { ["expense"] = "6000", ["payable"] = "2000" };

    private void AddChart()
    {
        _ = _harness.AddAccount("6000", type: LedgerAccountTypes.Expense);
        _ = _harness.AddAccount("2000", type: LedgerAccountTypes.Liability);
        _ = _harness.AddAccount("2200", type: LedgerAccountTypes.Liability);
    }
}
