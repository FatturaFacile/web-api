// <copyright file="SwissAnhangDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.SwissAnhang;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SwissAnhangDtoTests
{
    [Fact]
    public void Defaults_ShowTheDefaultsWithoutAnIdentifier()
    {
        var year = Guid.NewGuid();

        var dto = SwissAnhangDto.Defaults(year);

        Assert.Equal((null, year, "up_to_10"), (dto.Id, dto.FiscalYearId, dto.FteBand));
        Assert.Equal(("0.0000", "0.0000", "0.0000", "0.0000"), (dto.PledgedAssetsAmount, dto.LeasingCommitmentsAmount, dto.AuditorFeesAudit, dto.AuditorFeesOther));
        Assert.Null(dto.PensionFundLiabilitiesAmount);
        Assert.Null(dto.FireInsuranceValues);
        Assert.Null(dto.ExtraDisclosures);
        Assert.Null(dto.UpdatedAt);
        Assert.Equal(SwissAnhangFteBands.All, dto.AvailableFteBands);
    }

    [Fact]
    public void From_ShowsTheSavedNotes()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());
        note.SetFteBand(SwissAnhangFteBands.UpTo50);
        note.SetValuationPrinciples("Cost");
        note.SetPledgedAssetsAmount(12.5m);
        note.SetPledgedAssetsDetails("Mortgage");
        note.SetLeasingCommitmentsAmount(3m);
        note.SetLeasingCommitmentsDetails("Lease");
        note.SetPensionFundLiabilitiesAmount(0m);
        note.SetPensionFundLiabilitiesDetails("Fund");
        note.SetFireInsuranceValues(/*lang=json,strict*/ """[{"asset":"Hall","value":100}]""");
        note.SetSubsequentEvents("None");
        note.SetAuditorFeesAudit(7m);
        note.SetAuditorFeesOther(1m);
        note.SetExtraDisclosures(/*lang=json,strict*/ """{"a":1}""");

        var dto = SwissAnhangDto.From(note);

        Assert.Equal((note.Id, note.FiscalYearId, "up_to_50", "Cost"), (dto.Id, dto.FiscalYearId, dto.FteBand, dto.ValuationPrinciples));
        Assert.Equal(("12.5000", "Mortgage", "3.0000", "Lease"), (dto.PledgedAssetsAmount, dto.PledgedAssetsDetails, dto.LeasingCommitmentsAmount, dto.LeasingCommitmentsDetails));
        Assert.Equal(("0.0000", "Fund", "None", "7.0000", "1.0000"), (dto.PensionFundLiabilitiesAmount, dto.PensionFundLiabilitiesDetails, dto.SubsequentEvents, dto.AuditorFeesAudit, dto.AuditorFeesOther));
        Assert.Equal(JsonValueKind.Array, dto.FireInsuranceValues!.Value.ValueKind);
        Assert.Equal(100, dto.FireInsuranceValues.Value[0].GetProperty("value").GetInt32());
        Assert.Equal(1, dto.ExtraDisclosures!.Value.GetProperty("a").GetInt32());
    }

    [Fact]
    public void From_RejectsANullNote() =>
        Assert.Throws<ArgumentNullException>(() => SwissAnhangDto.From(null!));
}
