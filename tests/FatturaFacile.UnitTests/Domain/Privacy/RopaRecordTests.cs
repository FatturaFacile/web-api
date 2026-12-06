// <copyright file="RopaRecordTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class RopaRecordTests
{
    [Fact]
    public void Constructor_TrimsAndStartsActive()
    {
        var record = Record();

        Assert.Equal(("ROPA-1", "Invoicing", "Bill customers"), (record.ActivityCode, record.ActivityName, record.Purpose));
        Assert.True(record.IsActive);
        Assert.False(record.HasCrossBorderTransfers);
        Assert.Empty(record.CrossBorderTransfers);
    }

    [Theory]
    [InlineData(" ", "n", "p", RopaLegalBases.Consent, 1)]
    [InlineData("c", " ", "p", RopaLegalBases.Consent, 1)]
    [InlineData("c", "n", " ", RopaLegalBases.Consent, 1)]
    [InlineData("c", "n", "p", "whim", 1)]
    [InlineData("c", "n", "p", RopaLegalBases.Consent, -1)]
    [InlineData("c", "n", "p", RopaLegalBases.Consent, 1201)]
    public void Constructor_RefusesInvalidValues(string code, string name, string purpose, string basis, int months) =>
        Assert.ThrowsAny<ArgumentException>(() => new RopaRecord(code, name, purpose, basis, months));

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var record = Record();

        record.ChangeCode("ROPA-2");
        record.Rename("Payroll");
        record.ChangePurpose("Pay people");
        record.ChangeLegalBasis(RopaLegalBases.LegalObligation);
        record.SetDataSubjectCategories([" Employees ", " "]);
        record.SetPersonalDataCategories(["Identity"]);
        record.SetRecipientCategories(["Bank"]);
        record.SetTechnicalOrganizationalMeasures(["TLS"]);
        record.SetCrossBorderTransfers([new RopaCrossBorderTransfer("CH", true, "Adequacy")]);
        record.ChangeRetentionPeriod(0);
        record.SetRetentionLegalReference(" Art. 958f ");
        record.SetActive(active: false);

        Assert.Equal(("ROPA-2", "Payroll", "Pay people", RopaLegalBases.LegalObligation), (record.ActivityCode, record.ActivityName, record.Purpose, record.LegalBasis));
        Assert.Equal(["Employees"], record.DataSubjectCategories);
        Assert.Equal(["Identity"], record.PersonalDataCategories);
        Assert.Equal(["Bank"], record.RecipientCategories);
        Assert.Equal(["TLS"], record.TechnicalOrganizationalMeasures);
        Assert.True(record.HasCrossBorderTransfers);
        Assert.Equal(0, record.RetentionPeriodMonths);
        Assert.Equal("Art. 958f", record.RetentionLegalReference);
        Assert.False(record.IsActive);
    }

    [Fact]
    public void ClearingTheTransfers_ResetsTheFlag_AndBlankReferencesClear()
    {
        var record = Record();
        record.SetCrossBorderTransfers([new RopaCrossBorderTransfer("CH", true, "x")]);
        record.SetRetentionLegalReference("x");

        record.SetCrossBorderTransfers([]);
        record.SetRetentionLegalReference(null);

        Assert.False(record.HasCrossBorderTransfers);
        Assert.Null(record.RetentionLegalReference);
    }

    [Fact]
    public void NullCollections_AreRefused()
    {
        var record = Record();

        Assert.Throws<ArgumentNullException>(() => record.SetDataSubjectCategories(null!));
        Assert.Throws<ArgumentNullException>(() => record.SetCrossBorderTransfers(null!));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var record = Record();
        var tenant = Guid.NewGuid();

        record.AssignTenant(tenant);

        Assert.Equal(tenant, record.TenantId);
    }

    private static RopaRecord Record() => new(" ROPA-1 ", " Invoicing ", " Bill customers ", RopaLegalBases.Contract, 120);
}
