// <copyright file="LifecycleValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.RecurringContracts.Indexation;
using FatturaFacile.Application.RecurringContracts.Lifecycle;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The rules of the lifecycle, indexation and billing run forms.
/// </summary>
public sealed class LifecycleValidatorTests
{
    private readonly CancelRecurringContractCommandValidator _cancel = new();
    private readonly RenewRecurringContractCommandValidator _renew = new();
    private readonly PreviewBillingQueryValidator _preview = new();

    [Fact]
    public void Cancel_AcceptsNoReasonAndAShortOne()
    {
        var id = Guid.NewGuid();

        Assert.True(_cancel.Validate(new CancelRecurringContractCommand(id)).IsValid);
        Assert.True(_cancel.Validate(new CancelRecurringContractCommand(id) { CancellationReason = new Optional<string?>(value: null) }).IsValid);
        Assert.True(_cancel.Validate(new CancelRecurringContractCommand(id) { CancellationReason = new Optional<string?>(new string('x', 500)) }).IsValid);
    }

    [Fact]
    public void Cancel_RefusesALongReason()
    {
        var result = _cancel.Validate(new CancelRecurringContractCommand(Guid.NewGuid()) { CancellationReason = new Optional<string?>(new string('x', 501)) });

        var failure = Assert.Single(result.Errors);
        Assert.Equal("cancellation_reason", failure.PropertyName);
        Assert.Equal("The cancellation reason field must not be greater than 500 characters.", failure.ErrorMessage);
    }

    [Fact]
    public void Renew_AcceptsNoMonthsAndAPositiveNumber()
    {
        var id = Guid.NewGuid();

        Assert.True(_renew.Validate(new RenewRecurringContractCommand(id)).IsValid);
        Assert.True(_renew.Validate(new RenewRecurringContractCommand(id) { RenewalMonths = new Optional<int?>(1) }).IsValid);
    }

    [Fact]
    public void Renew_RefusesLessThanOneMonth()
    {
        var result = _renew.Validate(new RenewRecurringContractCommand(Guid.NewGuid()) { RenewalMonths = new Optional<int?>(0) });

        var failure = Assert.Single(result.Errors);
        Assert.Equal("renewal_months", failure.PropertyName);
        Assert.Equal("The renewal months field must be at least 1.", failure.ErrorMessage);
    }

    [Fact]
    public async Task ApplyIndexation_RequiresAKnownRate()
    {
        var rates = new Mock<IRepository<PriceIndexRate>>();
        var validator = new ApplyContractIndexationCommandValidator(rates.Object);
        var known = Guid.NewGuid();
        _ = rates.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PriceIndexRate, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var missing = await validator.ValidateAsync(new ApplyContractIndexationCommand(Guid.NewGuid()));
        var unknown = await validator.ValidateAsync(new ApplyContractIndexationCommand(Guid.NewGuid()) { PriceIndexRateId = new Optional<Guid?>(known) });
        _ = rates.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PriceIndexRate, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var valid = await validator.ValidateAsync(new ApplyContractIndexationCommand(Guid.NewGuid()) { PriceIndexRateId = new Optional<Guid?>(known) });

        Assert.Equal("The price index rate id field is required.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("The selected price index rate id is invalid.", Assert.Single(unknown.Errors).ErrorMessage);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task Run_ChecksTheContractIds()
    {
        var contracts = new Mock<IRepository<RecurringContract>>();
        var existing = new RecurringContract(Guid.NewGuid(), "CTR-1", "Title", "maintenance", new DateOnly(2026, 1, 1), "CHF");
        _ = contracts.Setup(r => r.ListAsync(It.IsAny<System.Linq.Expressions.Expression<Func<RecurringContract, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([existing]);
        var validator = new RunBillingCommandValidator(contracts.Object);
        IReadOnlyList<string> ids = [existing.Id.ToString("D"), "not-a-uuid", Guid.NewGuid().ToString("D")];

        var none = await validator.ValidateAsync(new RunBillingCommand());
        var nothing = await validator.ValidateAsync(new RunBillingCommand { ContractIds = new Optional<IReadOnlyList<string>?>(value: null) });
        var good = await validator.ValidateAsync(new RunBillingCommand { ContractIds = new Optional<IReadOnlyList<string>?>([existing.Id.ToString("D")]) });
        var bad = await validator.ValidateAsync(new RunBillingCommand { ContractIds = new Optional<IReadOnlyList<string>?>(ids) });

        Assert.True(none.IsValid && nothing.IsValid && good.IsValid);
        Assert.Equal(["contract_ids.1", "contract_ids.2"], bad.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(bad.Errors, e => string.Equals(e.ErrorMessage, "The contract ids.1 field must be a valid UUID.", StringComparison.Ordinal));
        Assert.Contains(bad.Errors, e => string.Equals(e.ErrorMessage, "The selected contract_ids.2 is invalid.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("2026-03-31", true)]
    [InlineData("soon", false)]
    [InlineData("2026-02-30", false)]
    [InlineData("31/03/2026", false)]
    public void Preview_AcceptsOnlyADateInYearMonthDay(string? cutoff, bool valid)
    {
        var result = _preview.Validate(new PreviewBillingQuery(cutoff));

        Assert.Equal(valid, result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal("cutoff_date", e.PropertyName));
    }
}
