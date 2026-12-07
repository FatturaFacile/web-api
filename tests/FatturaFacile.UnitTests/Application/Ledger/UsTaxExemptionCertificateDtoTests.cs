// <copyright file="UsTaxExemptionCertificateDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxExemptionCertificateDtoTests
{
    [Fact]
    public void From_FormatsTheDays()
    {
        var contact = Guid.NewGuid();
        var jurisdiction = Guid.NewGuid();
        var certificate = new UsTaxExemptionCertificate(contact, "ny", "C-1", new DateOnly(2026, 1, 1));
        certificate.Revise(jurisdiction, "C-1", "government", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), isActive: false, notes: "memo");

        var dto = UsTaxExemptionCertificateDto.From(certificate);

        Assert.Equal((certificate.Id, contact, jurisdiction, "NY", "C-1", "government", "2026-01-01", "2026-12-31", false, "memo"), (dto.Id, dto.ContactId, dto.JurisdictionId, dto.State, dto.CertificateNumber, dto.Reason, dto.IssuedOn, dto.ExpiresOn, dto.IsActive, dto.Notes));
    }

    [Fact]
    public void From_LeavesTheUnsetFieldsNull()
    {
        var dto = UsTaxExemptionCertificateDto.From(new UsTaxExemptionCertificate(Guid.NewGuid(), "NY", "C-1", new DateOnly(2026, 1, 1)));

        Assert.Equal((null, null, null), (dto.JurisdictionId, dto.ExpiresOn, dto.Notes));
    }

    [Fact]
    public void From_RejectsAMissingCertificate() =>
        Assert.Throws<ArgumentNullException>(() => UsTaxExemptionCertificateDto.From(null!));
}
