// <copyright file="SaveUsTaxRateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxRateCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_AddsARateToTheJurisdiction()
    {
        _harness.GrantAccounting();
        var jurisdiction = _harness.AddJurisdiction();

        var dto = await Handler().Handle(
            new SaveUsTaxRateCommand(JurisdictionId: jurisdiction.Id)
            {
                RatePercent = Some<decimal?>(7.25m),
                EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
                EffectiveTo = Some<DateOnly?>(new DateOnly(2026, 12, 31)),
                AppliesToShipping = Some<bool?>(true),
            },
            CancellationToken.None);

        Assert.Equal((jurisdiction.Id, "7.2500", "2026-01-01", "2026-12-31", true), (dto.JurisdictionId, dto.RatePercent, dto.EffectiveFrom, dto.EffectiveTo, dto.AppliesToShipping));
        _ = Assert.Single(_harness.Rates.Added);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ARateWithoutOptionalFieldsIsOpenAndDoesNotApplyToShipping()
    {
        _harness.GrantAccounting();
        var jurisdiction = _harness.AddJurisdiction();

        var dto = await Handler().Handle(
            new SaveUsTaxRateCommand(JurisdictionId: jurisdiction.Id) { RatePercent = Some<decimal?>(5m), EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)) },
            CancellationToken.None);

        Assert.Equal((null, false), (dto.EffectiveTo, dto.AppliesToShipping));
    }

    [Fact]
    public async Task Handle_AddingToAMissingJurisdictionIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUsTaxRateCommand(JurisdictionId: Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var rate = _harness.AddRate(_harness.AddJurisdiction(), 7m, "2025-01-01", "2025-12-31", shipping: true);

        var dto = await Handler().Handle(new SaveUsTaxRateCommand(RateId: rate.Id) { RatePercent = Some<decimal?>(8m) }, CancellationToken.None);

        Assert.Equal(("8.0000", "2025-01-01", "2025-12-31", true), (dto.RatePercent, dto.EffectiveFrom, dto.EffectiveTo, dto.AppliesToShipping));
    }

    [Fact]
    public async Task Handle_UpdateWithAnExplicitNullOpensThePeriod()
    {
        _harness.GrantAccounting();
        var rate = _harness.AddRate(_harness.AddJurisdiction(), 7m, "2025-01-01", "2025-12-31");

        var dto = await Handler().Handle(
            new SaveUsTaxRateCommand(RateId: rate.Id) { EffectiveTo = Some<DateOnly?>(null), EffectiveFrom = Some<DateOnly?>(new DateOnly(2025, 2, 1)), AppliesToShipping = Some<bool?>(true) },
            CancellationToken.None);

        Assert.Equal((null, "2025-02-01", true), (dto.EffectiveTo, dto.EffectiveFrom, dto.AppliesToShipping));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAPeriodThatEndsBeforeItStarts()
    {
        _harness.GrantAccounting();
        var rate = _harness.AddRate(_harness.AddJurisdiction(), 7m, "2025-01-01", "2025-12-31");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUsTaxRateCommand(RateId: rate.Id) { EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)) }, CancellationToken.None));

        Assert.Equal(["effective_to"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingRateIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUsTaxRateCommand(RateId: Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new SaveUsTaxRateCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private SaveUsTaxRateCommandHandler Handler() => new(_harness.Access, _harness.Jurisdictions, _harness.Rates, _harness.Ledger.UnitOfWork.Object);
}
