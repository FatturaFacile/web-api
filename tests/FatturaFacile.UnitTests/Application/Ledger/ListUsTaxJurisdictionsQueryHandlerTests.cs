// <copyright file="ListUsTaxJurisdictionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUsTaxJurisdictionsQueryHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_ListsByStateThenCodeWithTheRatesLatestFirst()
    {
        _harness.GrantAccounting();
        var texas = _harness.AddJurisdiction("US-TX", "TX");
        var california = _harness.AddJurisdiction("US-CA", "CA");
        var county = _harness.AddJurisdiction("CA-KERN", "CA", UsTaxVocabulary.LevelCounty, county: "Kern");
        _ = _harness.AddRate(california, 7.25m, "2020-01-01");
        _ = _harness.AddRate(california, 7.5m, "2026-01-01");
        _ = _harness.AddRate(texas, 6.25m);

        var rows = await Handler().Handle(new ListUsTaxJurisdictionsQuery(), CancellationToken.None);

        Assert.Equal(["CA-KERN", "US-CA", "US-TX"], rows.Select(r => r.Code));
        Assert.Equal(["7.5000", "7.2500"], rows.Single(r => r.Id == california.Id).Rates.Select(r => r.RatePercent));
        Assert.Empty(rows.Single(r => r.Id == county.Id).Rates);
    }

    [Fact]
    public async Task Handle_FiltersByTheStateIgnoringTheCase()
    {
        _harness.GrantAccounting();
        _ = _harness.AddJurisdiction("US-TX", "TX");
        _ = _harness.AddJurisdiction("US-CA", "CA");

        var rows = await Handler().Handle(new ListUsTaxJurisdictionsQuery(" ca "), CancellationToken.None);
        var blank = await Handler().Handle(new ListUsTaxJurisdictionsQuery(" "), CancellationToken.None);

        Assert.Equal(["US-CA"], rows.Select(r => r.Code));
        Assert.Equal(2, blank.Count);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUsTaxJurisdictionsQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUsTaxJurisdictionsQueryHandler Handler() => new(_harness.Access, _harness.Jurisdictions, _harness.Rates);
}
