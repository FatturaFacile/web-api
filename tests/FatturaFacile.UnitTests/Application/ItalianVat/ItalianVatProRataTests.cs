// <copyright file="ItalianVatProRataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatProRataTests
{
    private readonly ItalianVatDeclarationHarness _harness = new();

    [Theory]
    [InlineData("0", "0", 100)]
    [InlineData("0", "300", 0)]
    [InlineData("100", "300", 34)]
    [InlineData("200", "300", 67)]
    [InlineData("150", "300", 50)]
    [InlineData("300", "300", 100)]
    [InlineData("50.0000000001", "100", 50)]
    [InlineData("50.001", "100", 51)]
    public void Percentage_IsRoundedUpToTheNextUnit(string deductible, string total, int expected) =>
        Assert.Equal(expected, ItalianVatProRataCalculator.Percentage(Amount(deductible), Amount(total)));

    [Theory]
    [InlineData("-1", "10")]
    [InlineData("11", "10")]
    public void Percentage_RefusesInconsistentOperations(string deductible, string total)
    {
        var refusal = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatProRataCalculator.Percentage(Amount(deductible), Amount(total)));

        Assert.Equal("italian_vat_pro_rata_operations_inconsistent", refusal.Code);
    }

    [Fact]
    public async Task Save_RecordsTheProvisionalPercentageThenClosesTheYear()
    {
        var provisional = await Save(100m, 300m, definitive: null);
        var definitive = await Save(200.004m, 300m, definitive: true);
        var locked = await Assert.ThrowsAsync<ConflictException>(() => Save(1m, 2m, definitive: false));

        Assert.Equal((34, null, false), (provisional.ProvisionalPercentage, provisional.DefinitivePercentage, provisional.IsDefinitive));
        Assert.Equal((34, 67, true, "200.00", "300.00"), (definitive.ProvisionalPercentage, definitive.DefinitivePercentage, definitive.IsDefinitive, definitive.DeductibleOperations, definitive.TotalOperations));
        Assert.Equal(provisional.Id, definitive.Id);
        Assert.Equal("italian_vat_pro_rata_year_closed", locked.Code);
    }

    [Fact]
    public async Task Save_ANewDefinitiveYearAlsoSetsTheProvisionalPercentage()
    {
        var saved = await Save(1m, 2m, definitive: true);

        Assert.Equal((50, 50, true), (saved.ProvisionalPercentage, saved.DefinitivePercentage, saved.IsDefinitive));
    }

    [Fact]
    public async Task Get_ReturnsTheRateAndThePercentageInForce()
    {
        var handler = new GetItalianVatProRataQueryHandler(_harness.Rates, _harness.ProRata);
        var empty = await handler.Handle(new GetItalianVatProRataQuery(2025), CancellationToken.None);
        _ = await Save(1m, 4m, definitive: true);

        var own = await handler.Handle(new GetItalianVatProRataQuery(2025), CancellationToken.None);
        var next = await handler.Handle(new GetItalianVatProRataQuery(2026), CancellationToken.None);

        Assert.Equal((null, 100), (empty.Rate, empty.PercentageInForce));
        Assert.Equal((2025, 25), (own.Rate!.Year, own.PercentageInForce));
        Assert.Null(next.Rate);
        Assert.Equal(25, next.PercentageInForce);
    }

    [Fact]
    public void Validator_ChecksTheOperations()
    {
        var validator = new SaveItalianVatProRataCommandValidator();

        var missing = validator.Validate(new SaveItalianVatProRataCommand());
        var negative = validator.Validate(new SaveItalianVatProRataCommand { DeductibleOperations = -1m, TotalOperations = -1m });
        var large = validator.Validate(new SaveItalianVatProRataCommand { DeductibleOperations = 1e14m, TotalOperations = 1e14m });
        var valid = validator.Validate(new SaveItalianVatProRataCommand { DeductibleOperations = 0m, TotalOperations = 0m });

        Assert.All(new[] { missing, negative, large }, r => Assert.Equal(["deductible_operations", "total_operations"], r.Errors.Select(e => e.PropertyName)));
        Assert.True(valid.IsValid);
    }

    private static decimal Amount(string value) => decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);

    private Task<ItalianVatProRataRateDto> Save(decimal deductible, decimal total, bool? definitive) =>
        new SaveItalianVatProRataCommandHandler(_harness.Rates, _harness.UnitOfWork.Object).Handle(
            new SaveItalianVatProRataCommand { Year = 2025, DeductibleOperations = deductible, TotalOperations = total, Definitive = definitive },
            CancellationToken.None);
}
