// <copyright file="GetSwissAnhangQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.SwissAnhang;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetSwissAnhangQueryHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_ShowsTheDefaultsOfAYearWithoutNotes()
    {
        var dto = await Handler().Handle(new GetSwissAnhangQuery(_harness.Year.Id), CancellationToken.None);

        Assert.Equal((null, _harness.Year.Id, "up_to_10"), (dto.Id, dto.FiscalYearId, dto.FteBand));
    }

    [Fact]
    public async Task Handle_ShowsTheSavedNotesOfTheYearOnly()
    {
        var mine = new SwissStatutoryNote(_harness.Year.Id);
        mine.SetFteBand(SwissAnhangFteBands.Over250);
        _harness.Notes.Items.Add(new SwissStatutoryNote(Guid.NewGuid()));
        _harness.Notes.Items.Add(mine);

        var dto = await Handler().Handle(new GetSwissAnhangQuery(_harness.Year.Id), CancellationToken.None);

        Assert.Equal((mine.Id, "over_250"), (dto.Id, dto.FteBand));
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYear() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetSwissAnhangQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetSwissAnhangQueryHandler Handler() => new(_harness.Calendar, _harness.Notes);
}
