// <copyright file="UsTaxExemptionCertificateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsTaxExemptionCertificateTests
{
    private static readonly DateOnly Issued = new(2026, 1, 1);

    [Fact]
    public void Constructor_UsesTheDefaults()
    {
        var contact = Guid.NewGuid();

        var certificate = new UsTaxExemptionCertificate(contact, "ny", " C-1 ", Issued);

        Assert.Equal((contact, "NY", "C-1", "resale", Issued, true), (certificate.ContactId, certificate.State, certificate.CertificateNumber, certificate.Reason, certificate.IssuedOn, certificate.IsActive));
        Assert.Null(certificate.JurisdictionId);
        Assert.Null(certificate.ExpiresOn);
        Assert.Null(certificate.Notes);
    }

    [Fact]
    public void Constructor_RequiresANumber() =>
        Assert.ThrowsAny<ArgumentException>(() => new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", " ", Issued));

    [Fact]
    public void Revise_ReplacesTheAttributes()
    {
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);
        var jurisdiction = Guid.NewGuid();

        certificate.Revise(jurisdiction, "C-2", "government", Issued.AddDays(1), Issued.AddDays(30), isActive: false, notes: " memo ");

        Assert.Equal((jurisdiction, "C-2", "government", Issued.AddDays(1), Issued.AddDays(30), false, "memo"), (certificate.JurisdictionId, certificate.CertificateNumber, certificate.Reason, certificate.IssuedOn, certificate.ExpiresOn, certificate.IsActive, certificate.Notes));
    }

    [Fact]
    public void Revise_RejectsAnUnknownReason()
    {
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);

        Assert.Throws<ArgumentException>(() => certificate.Revise(null, "C-1", "gift", Issued, null, isActive: true, notes: null));
    }

    [Fact]
    public void Revise_RejectsAnExpiryBeforeTheIssueDay()
    {
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);

        Assert.Throws<ArgumentOutOfRangeException>(() => certificate.Revise(null, "C-1", "resale", Issued, Issued.AddDays(-1), isActive: true, notes: null));
    }

    [Fact]
    public void Exempts_ChecksTheStatusThePeriodAndTheJurisdiction()
    {
        var jurisdiction = Guid.NewGuid();
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);
        certificate.Revise(null, "C-1", "resale", Issued, Issued.AddDays(10), isActive: true, notes: null);

        Assert.True(certificate.Exempts(Issued, jurisdiction));
        Assert.True(certificate.Exempts(Issued.AddDays(10), jurisdiction));
        Assert.False(certificate.Exempts(Issued.AddDays(-1), jurisdiction));
        Assert.False(certificate.Exempts(Issued.AddDays(11), jurisdiction));

        certificate.Revise(null, "C-1", "resale", Issued, null, isActive: true, notes: null);
        Assert.True(certificate.Exempts(new DateOnly(2090, 1, 1), jurisdiction));

        certificate.Revise(null, "C-1", "resale", Issued, null, isActive: false, notes: null);
        Assert.False(certificate.Exempts(Issued, jurisdiction));
    }

    [Fact]
    public void Exempts_ALimitedCertificateCoversOnlyItsJurisdiction()
    {
        var own = Guid.NewGuid();
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);
        certificate.Revise(own, "C-1", "resale", Issued, null, isActive: true, notes: null);

        Assert.True(certificate.Exempts(Issued, own));
        Assert.False(certificate.Exempts(Issued, Guid.NewGuid()));
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var certificate = new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", Issued);
        var tenant = Guid.NewGuid();

        certificate.AssignTenant(tenant);

        Assert.Equal(tenant, certificate.TenantId);
    }
}
