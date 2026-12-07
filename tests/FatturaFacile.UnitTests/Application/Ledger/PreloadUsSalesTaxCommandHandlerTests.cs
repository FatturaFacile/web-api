// <copyright file="PreloadUsSalesTaxCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreloadUsSalesTaxCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_PreloadsEveryStateOfTheCatalogWhenNoneIsGiven()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(new PreloadUsSalesTaxCommand(), CancellationToken.None);

        Assert.Equal(UsSalesTaxRateCatalog.States.Count, dto.Created.Count);
        Assert.Empty(dto.Skipped);
        Assert.Equal(UsSalesTaxRateCatalog.States.Count, _harness.Jurisdictions.Items.Count);
        Assert.Equal(UsSalesTaxRateCatalog.States.Count, _harness.Rates.Items.Count);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_PreloadsTheGivenStatesOnceAndSkipsTheExistingOnes()
    {
        _harness.GrantAccounting();
        _ = _harness.AddJurisdiction("MY-TX", "TX");

        var dto = await Handler().Handle(new PreloadUsSalesTaxCommand { States = ["CA", "TX", "CA"] }, CancellationToken.None);
        var again = await Handler().Handle(new PreloadUsSalesTaxCommand { States = ["CA"] }, CancellationToken.None);

        Assert.Equal(["CA"], dto.Created);
        Assert.Equal(["TX"], dto.Skipped);
        Assert.Empty(again.Created);
        Assert.Equal(["CA"], again.Skipped);
        var california = Assert.Single(_harness.Jurisdictions.Items, j => string.Equals(j.State, "CA", StringComparison.Ordinal));
        var rate = Assert.Single(_harness.Rates.Items);
        Assert.Equal(("US-CA", "California state sales tax", "state"), (california.Code, california.Name, california.Level));
        Assert.Equal((california.Id, 7.25m, UsSalesTaxRateCatalog.EffectiveFrom, null, false), (rate.JurisdictionId, rate.RatePercent, rate.EffectiveFrom, rate.EffectiveTo, rate.AppliesToShipping));
    }

    [Fact]
    public async Task Handle_CopiesTheShippingFlagOfTheCatalog()
    {
        _harness.GrantAccounting();

        _ = await Handler().Handle(new PreloadUsSalesTaxCommand { States = ["TX"] }, CancellationToken.None);

        Assert.True(Assert.Single(_harness.Rates.Items).AppliesToShipping);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new PreloadUsSalesTaxCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PreloadUsSalesTaxCommandHandler Handler() => new(_harness.Access, _harness.Preloader, _harness.Ledger.UnitOfWork.Object);
}
