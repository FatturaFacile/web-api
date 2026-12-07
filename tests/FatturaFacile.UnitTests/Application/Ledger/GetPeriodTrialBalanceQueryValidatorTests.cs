// <copyright file="GetPeriodTrialBalanceQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetPeriodTrialBalanceQueryValidatorTests
{
    private readonly GetPeriodTrialBalanceQueryValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsAPeriodWithOrWithoutACurrency()
    {
        Assert.True((await _validator.ValidateAsync(new GetPeriodTrialBalanceQuery { FiscalPeriodId = Guid.NewGuid() })).IsValid);
        Assert.True((await _validator.ValidateAsync(new GetPeriodTrialBalanceQuery { FiscalPeriodId = Guid.NewGuid(), PresentationCurrency = "USD" })).IsValid);
    }

    [Fact]
    public async Task Validate_RequiresThePeriod()
    {
        var result = await _validator.ValidateAsync(new GetPeriodTrialBalanceQuery());

        Assert.Equal("fiscal_period_id", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task Validate_RejectsACurrencyThatIsNotThreeCharacters()
    {
        var result = await _validator.ValidateAsync(new GetPeriodTrialBalanceQuery { FiscalPeriodId = Guid.NewGuid(), PresentationCurrency = "EURO" });

        Assert.Equal("presentation_currency", Assert.Single(result.Errors).PropertyName);
    }
}
