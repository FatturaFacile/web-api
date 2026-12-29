// <copyright file="PreviewAccountingTemplateQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewAccountingTemplateQueryValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAnAmountAlone() =>
        Assert.Empty(await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid()) { Amount = 1m }));

    [Fact]
    public async Task Validate_AcceptsEveryInput() =>
        Assert.Empty(await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid())
        {
            Amount = 10m,
            TaxRate = 100m,
            Accounts = new Dictionary<string, string?>(StringComparer.Ordinal) { ["a"] = "1000" },
            CostCenterId = Guid.NewGuid(),
        }));

    [Fact]
    public async Task Validate_RequiresAPositiveAmount()
    {
        Assert.Equal(["amount"], await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid())));
        Assert.Equal(["amount"], await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid()) { Amount = 0m }));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public async Task Validate_KeepsTheTaxRateBetween0And100(double rate) =>
        Assert.Equal(["tax_rate"], await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid()) { Amount = 1m, TaxRate = Math.Round((decimal)rate, 8, MidpointRounding.ToEven) }));

    [Fact]
    public async Task Validate_LimitsTheLengthOfTheAccountReferences()
    {
        var query = new PreviewAccountingTemplateQuery(Guid.NewGuid())
        {
            Amount = 1m,
            Accounts = new Dictionary<string, string?>(StringComparer.Ordinal) { ["a"] = new string('x', 61), ["b"] = null },
        };

        Assert.Equal(["accounts.a"], await ErrorsAsync(query));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownCostCenter()
    {
        var costCenter = Guid.NewGuid();
        _harness.References.Setup(r => r.CostCenterExistsAsync(costCenter, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        Assert.Equal(["cost_center_id"], await ErrorsAsync(new PreviewAccountingTemplateQuery(Guid.NewGuid()) { Amount = 1m, CostCenterId = costCenter }));
    }

    [Fact]
    public void Constructor_RejectsNullReferences() =>
        Assert.Throws<ArgumentNullException>(() => new PreviewAccountingTemplateQueryValidator(null!));

    private async Task<IReadOnlyList<string>> ErrorsAsync(PreviewAccountingTemplateQuery query)
    {
        var result = await new PreviewAccountingTemplateQueryValidator(_harness.References.Object).ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
