// <copyright file="LookupUsSalesTaxQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LookupUsSalesTaxQueryHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheApplicableRatesAndTheCombinedRate()
    {
        _harness.GrantAccounting();
        var state = _harness.AddJurisdiction();
        var city = _harness.AddJurisdiction("CA-SF", "CA", UsTaxVocabulary.LevelCity, city: "San Francisco");
        _ = _harness.AddRate(state, 7.25m, shipping: true);
        _ = _harness.AddRate(city, 1.25m);
        _ = _harness.AddNexus("CA");

        var dto = await Handler().Handle(new LookupUsSalesTaxQuery { State = "ca", City = "san francisco", Zip = "94105" }, CancellationToken.None);

        Assert.Equal(("CA", "94105", "2027-01-15", "8.5000", true), (dto.State, dto.Zip, dto.Date, dto.CombinedRatePercent, dto.Nexus));
        Assert.Equal([("US-CA", "state", "7.2500", true), ("CA-SF", "city", "1.2500", false)], dto.Jurisdictions.Select(j => (j.Code, j.Level, j.RatePercent, j.AppliesToShipping)));
    }

    [Fact]
    public async Task Handle_DerivesTheStateFromTheZipCode()
    {
        _harness.GrantAccounting();
        _ = _harness.AddRate(_harness.AddJurisdiction(), 7.25m);

        var dto = await Handler().Handle(new LookupUsSalesTaxQuery { Zip = "94105-1234", Date = new DateOnly(2026, 3, 1) }, CancellationToken.None);

        Assert.Equal(("CA", "2026-03-01", false), (dto.State, dto.Date, dto.Nexus));
        _ = Assert.Single(dto.Jurisdictions);
    }

    [Theory]
    [InlineData("00000")]
    [InlineData("abc12")]
    [InlineData("12")]
    public async Task Handle_RefusesAZipCodeThatBelongsToNoState(string zip)
    {
        _harness.GrantAccounting();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new LookupUsSalesTaxQuery { Zip = zip }, CancellationToken.None));

        Assert.Equal(["zip"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AStateWithoutDataGivesAnEmptyLookup()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(new LookupUsSalesTaxQuery { State = "TX" }, CancellationToken.None);

        Assert.Empty(dto.Jurisdictions);
        Assert.Equal(("0.0000", null), (dto.CombinedRatePercent, dto.Zip));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new LookupUsSalesTaxQuery { State = "CA" }, CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private LookupUsSalesTaxQueryHandler Handler() => new(_harness.Access, _harness.Resolver, _harness.Nexuses, _harness.Ledger.Clock.Object);
}
