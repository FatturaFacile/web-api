// <copyright file="SwissStatutoryNoteTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class SwissStatutoryNoteTests
{
    [Fact]
    public void NewNote_HasTheDefaults()
    {
        var year = Guid.NewGuid();

        var note = new SwissStatutoryNote(year);

        Assert.Equal(year, note.FiscalYearId);
        Assert.Equal(SwissAnhangFteBands.UpTo10, note.FteBand);
        Assert.Equal((0m, 0m, 0m, 0m), (note.PledgedAssetsAmount, note.LeasingCommitmentsAmount, note.AuditorFeesAudit, note.AuditorFeesOther));
        Assert.Null(note.PensionFundLiabilitiesAmount);
        Assert.All(new[] { note.ValuationPrinciples, note.PledgedAssetsDetails, note.LeasingCommitmentsDetails, note.PensionFundLiabilitiesDetails, note.FireInsuranceValuesJson, note.SubsequentEvents, note.ExtraDisclosuresJson }, Assert.Null);
        Assert.Null(note.TenantId);
        Assert.Null(note.CompanyId);
    }

    [Fact]
    public void Assign_StampsTheTenantAndTheCompany()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());
        var (tenant, company) = (Guid.NewGuid(), Guid.NewGuid());

        note.AssignTenant(tenant);
        note.AssignCompany(company);

        Assert.Equal((tenant, company), (note.TenantId, note.CompanyId));
    }

    [Fact]
    public void SetFteBand_AcceptsABandAndNullRestoresTheDefault()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        note.SetFteBand(SwissAnhangFteBands.Over250);
        Assert.Equal(SwissAnhangFteBands.Over250, note.FteBand);

        note.SetFteBand(null);
        Assert.Equal(SwissAnhangFteBands.UpTo10, note.FteBand);
    }

    [Fact]
    public void SetFteBand_RejectsAnUnknownBand() =>
        Assert.Throws<ArgumentException>(() => new SwissStatutoryNote(Guid.NewGuid()).SetFteBand("huge"));

    [Fact]
    public void SetAmounts_RoundToFourDecimalsAndNullMeansZero()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        note.SetPledgedAssetsAmount(10.123456m);
        note.SetLeasingCommitmentsAmount(5m);
        note.SetAuditorFeesAudit(2.5m);
        note.SetAuditorFeesOther(1m);
        note.SetPensionFundLiabilitiesAmount(7m);

        Assert.Equal((10.1235m, 5m, 2.5m, 1m, 7m), (note.PledgedAssetsAmount, note.LeasingCommitmentsAmount, note.AuditorFeesAudit, note.AuditorFeesOther, note.PensionFundLiabilitiesAmount));

        note.SetPledgedAssetsAmount(null);
        note.SetLeasingCommitmentsAmount(null);
        note.SetAuditorFeesAudit(null);
        note.SetAuditorFeesOther(null);
        note.SetPensionFundLiabilitiesAmount(null);

        Assert.Equal((0m, 0m, 0m, 0m), (note.PledgedAssetsAmount, note.LeasingCommitmentsAmount, note.AuditorFeesAudit, note.AuditorFeesOther));
        Assert.Null(note.PensionFundLiabilitiesAmount);
    }

    [Fact]
    public void SetAmounts_RejectNegativeAmounts()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetPledgedAssetsAmount(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetPensionFundLiabilitiesAmount(-0.0001m));
    }

    [Fact]
    public void SetTexts_TrimAndClearBlankValues()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        note.SetValuationPrinciples("  Historical cost ");
        note.SetPledgedAssetsDetails("Mortgage");
        note.SetLeasingCommitmentsDetails("Car lease");
        note.SetPensionFundLiabilitiesDetails("Fund");
        note.SetSubsequentEvents("None");

        Assert.Equal(("Historical cost", "Mortgage", "Car lease", "Fund", "None"), (note.ValuationPrinciples, note.PledgedAssetsDetails, note.LeasingCommitmentsDetails, note.PensionFundLiabilitiesDetails, note.SubsequentEvents));

        note.SetValuationPrinciples("   ");
        note.SetSubsequentEvents(null);

        Assert.Null(note.ValuationPrinciples);
        Assert.Null(note.SubsequentEvents);
    }

    [Fact]
    public void SetTexts_RejectTextsLongerThanTheirColumn()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetPledgedAssetsDetails(new string('a', SwissStatutoryNote.DetailsMaxLength + 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetSubsequentEvents(new string('a', SwissStatutoryNote.SubsequentEventsMaxLength + 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetValuationPrinciples(new string('a', SwissStatutoryNote.ValuationMaxLength + 1)));
    }

    [Fact]
    public void SetStructures_KeepTheJson()
    {
        var note = new SwissStatutoryNote(Guid.NewGuid());

        note.SetFireInsuranceValues(/*lang=json,strict*/ """[{"asset":"Building","value":100}]""");
        note.SetExtraDisclosures(/*lang=json,strict*/ """{"note":"x"}""");

        Assert.Equal(/*lang=json,strict*/ """[{"asset":"Building","value":100}]""", note.FireInsuranceValuesJson);
        Assert.Equal(/*lang=json,strict*/ """{"note":"x"}""", note.ExtraDisclosuresJson);

        note.SetFireInsuranceValues(null);
        note.SetExtraDisclosures(null);

        Assert.Null(note.FireInsuranceValuesJson);
        Assert.Null(note.ExtraDisclosuresJson);
    }
}
