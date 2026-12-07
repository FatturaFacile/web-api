// <copyright file="UpdateSwissAnhangCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.SwissAnhang;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateSwissAnhangCommandHandlerTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task Handle_TheFirstSaveCreatesTheNotesOfTheYear()
    {
        var command = new UpdateSwissAnhangCommand
        {
            FiscalYearId = _harness.Year.Id,
            FteBand = new Optional<string?>(SwissAnhangFteBands.UpTo50),
            PledgedAssetsAmount = new Optional<decimal?>(10m),
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.Notes.Items);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal((_harness.Year.Id, "up_to_50", "10.0000"), (dto.FiscalYearId, dto.FteBand, dto.PledgedAssetsAmount));
        Assert.Same(stored, Assert.Single(_harness.Notes.Added));
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatAreSent()
    {
        var existing = new SwissStatutoryNote(_harness.Year.Id);
        existing.SetFteBand(SwissAnhangFteBands.Over250);
        existing.SetSubsequentEvents("Kept");
        existing.SetAuditorFeesAudit(5m);
        _harness.Notes.Items.Add(existing);

        var dto = await Handler().Handle(new UpdateSwissAnhangCommand { FiscalYearId = _harness.Year.Id, AuditorFeesOther = new Optional<decimal?>(2m) }, CancellationToken.None);

        Assert.Equal(("over_250", "Kept", "5.0000", "2.0000"), (dto.FteBand, dto.SubsequentEvents, dto.AuditorFeesAudit, dto.AuditorFeesOther));
        Assert.Empty(_harness.Notes.Added);
    }

    [Fact]
    public async Task Handle_AppliesEveryFieldAndNullsClearOrResetThem()
    {
        var command = new UpdateSwissAnhangCommand
        {
            FiscalYearId = _harness.Year.Id,
            FteBand = new Optional<string?>(SwissAnhangFteBands.UpTo250),
            ValuationPrinciples = new Optional<string?>("Cost"),
            PledgedAssetsAmount = new Optional<decimal?>(1m),
            PledgedAssetsDetails = new Optional<string?>("P"),
            LeasingCommitmentsAmount = new Optional<decimal?>(2m),
            LeasingCommitmentsDetails = new Optional<string?>("L"),
            PensionFundLiabilitiesAmount = new Optional<decimal?>(3m),
            PensionFundLiabilitiesDetails = new Optional<string?>("F"),
            FireInsuranceValues = new Optional<JsonElement?>(JsonElement.Parse("""[{"v":1}]""")),
            SubsequentEvents = new Optional<string?>("E"),
            AuditorFeesAudit = new Optional<decimal?>(4m),
            AuditorFeesOther = new Optional<decimal?>(5m),
            ExtraDisclosures = new Optional<JsonElement?>(JsonElement.Parse("""{"x":true}""")),
        };

        var saved = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(("up_to_250", "Cost", "1.0000", "P", "2.0000", "L"), (saved.FteBand, saved.ValuationPrinciples, saved.PledgedAssetsAmount, saved.PledgedAssetsDetails, saved.LeasingCommitmentsAmount, saved.LeasingCommitmentsDetails));
        Assert.Equal(("3.0000", "F", "E", "4.0000", "5.0000"), (saved.PensionFundLiabilitiesAmount, saved.PensionFundLiabilitiesDetails, saved.SubsequentEvents, saved.AuditorFeesAudit, saved.AuditorFeesOther));
        Assert.Equal(1, saved.FireInsuranceValues!.Value[0].GetProperty("v").GetInt32());
        Assert.True(saved.ExtraDisclosures!.Value.GetProperty("x").GetBoolean());

        var cleared = await Handler().Handle(
            new UpdateSwissAnhangCommand
            {
                FiscalYearId = _harness.Year.Id,
                FteBand = new Optional<string?>(value: null),
                ValuationPrinciples = new Optional<string?>(value: null),
                PledgedAssetsAmount = new Optional<decimal?>(value: null),
                PensionFundLiabilitiesAmount = new Optional<decimal?>(value: null),
                FireInsuranceValues = new Optional<JsonElement?>(value: null),
                ExtraDisclosures = new Optional<JsonElement?>(value: null),
            },
            CancellationToken.None);

        Assert.Equal(("up_to_10", null, "0.0000", null), (cleared.FteBand, cleared.ValuationPrinciples, cleared.PledgedAssetsAmount, cleared.PensionFundLiabilitiesAmount));
        Assert.Null(cleared.FireInsuranceValues);
        Assert.Null(cleared.ExtraDisclosures);
        Assert.Single(_harness.Notes.Items);
    }

    [Fact]
    public async Task Handle_ThrowsForAnUnknownYearAndSavesNothing()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateSwissAnhangCommand { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

        Assert.Empty(_harness.Notes.Items);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private UpdateSwissAnhangCommandHandler Handler() => new(_harness.Calendar, _harness.Notes, _harness.Ledger.UnitOfWork.Object);
}
