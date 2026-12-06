// <copyright file="OverrideCostAccountCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class OverrideCostAccountCommandValidatorTests
{
    private readonly PassiveInvoicesHarness _harness = new();
    private readonly Mock<IChartAccountLookup> _accounts = new();
    private readonly Guid _account = Guid.NewGuid();

    public OverrideCostAccountCommandValidatorTests()
    {
        _ = _accounts.Setup(a => a.ExistsAsync(_account, It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task Validate_AcceptsAnExistingAccountWithoutLines()
    {
        var invoice = _harness.AddInvoice();

        var result = await Validator().ValidateAsync(new OverrideCostAccountCommand(invoice.Id, _account, null));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsTheLinesOfTheDocument()
    {
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(invoice);

        var result = await Validator().ValidateAsync(new OverrideCostAccountCommand(invoice.Id, _account, [line.Id.ToString()]));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheAccount()
    {
        var error = Assert.Single((await Validator().ValidateAsync(new OverrideCostAccountCommand(Guid.NewGuid(), null, null))).Errors);

        Assert.Equal("cost_account_id", error.PropertyName);
    }

    [Fact]
    public async Task Validate_RefusesAnUnknownAccount()
    {
        var error = Assert.Single((await Validator().ValidateAsync(new OverrideCostAccountCommand(Guid.NewGuid(), Guid.NewGuid(), null))).Errors);

        Assert.Equal("cost_account_id", error.PropertyName);
    }

    [Fact]
    public async Task Validate_RefusesMalformedLinesAndLinesOfAnotherDocument()
    {
        var invoice = _harness.AddInvoice();
        var other = _harness.AddInvoice(number: "F-2");
        var foreign = _harness.AddLine(other);

        var result = await Validator().ValidateAsync(new OverrideCostAccountCommand(invoice.Id, _account, ["not-a-guid", foreign.Id.ToString()]));

        Assert.Equal(["line_ids.0", "line_ids.1"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private OverrideCostAccountCommandValidator Validator() => new(_accounts.Object, _harness.Lines);
}
