// <copyright file="SaveUsTaxExemptionCertificateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxExemptionCertificateCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_CreatesACertificateWithTheDefaults()
    {
        _harness.GrantAccounting();
        var contact = Guid.NewGuid();

        var dto = await Handler().Handle(Create(contact), CancellationToken.None);

        Assert.Equal((contact, "CA", "CERT-9", "resale", "2026-01-01", true, null), (dto.ContactId, dto.State, dto.CertificateNumber, dto.Reason, dto.IssuedOn, dto.IsActive, dto.JurisdictionId));
        Assert.Equal((null, null), (dto.ExpiresOn, dto.Notes));
        _ = Assert.Single(_harness.Certificates.Added);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesACertificateWithEveryField()
    {
        _harness.GrantAccounting();
        var jurisdiction = Guid.NewGuid();

        var dto = await Handler().Handle(
            Create(Guid.NewGuid()) with
            {
                State = Some<string?>("tx"),
                JurisdictionId = Some<Guid?>(jurisdiction),
                Reason = Some<string?>("government"),
                ExpiresOn = Some<DateOnly?>(new DateOnly(2026, 12, 31)),
                IsActive = Some<bool?>(false),
                Notes = Some<string?>("Note"),
            },
            CancellationToken.None);

        Assert.Equal(("TX", jurisdiction, "government", "2026-12-31", false, "Note"), (dto.State, dto.JurisdictionId, dto.Reason, dto.ExpiresOn, dto.IsActive, dto.Notes));
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var certificate = _harness.AddCertificate(Guid.NewGuid(), "CA", "2025-01-01", "2025-12-31");

        var dto = await Handler().Handle(new SaveUsTaxExemptionCertificateCommand(certificate.Id) { Notes = Some<string?>("Updated") }, CancellationToken.None);

        Assert.Equal(("CERT-1", "resale", "2025-01-01", "2025-12-31", true, "Updated"), (dto.CertificateNumber, dto.Reason, dto.IssuedOn, dto.ExpiresOn, dto.IsActive, dto.Notes));
    }

    [Fact]
    public async Task Handle_UpdateChangesTheFieldsAndAnExplicitNullClearsTheOptionalOnes()
    {
        _harness.GrantAccounting();
        var certificate = _harness.AddCertificate(Guid.NewGuid(), "CA", "2025-01-01", "2025-12-31", Guid.NewGuid());

        var dto = await Handler().Handle(
            new SaveUsTaxExemptionCertificateCommand(certificate.Id)
            {
                JurisdictionId = Some<Guid?>(null),
                ExpiresOn = Some<DateOnly?>(null),
                CertificateNumber = Some<string?>("CERT-2"),
                Reason = Some<string?>("nonprofit"),
                IssuedOn = Some<DateOnly?>(new DateOnly(2025, 3, 1)),
                IsActive = Some<bool?>(false),
            },
            CancellationToken.None);

        Assert.Equal((null, null, "CERT-2", "nonprofit", "2025-03-01", false), (dto.JurisdictionId, dto.ExpiresOn, dto.CertificateNumber, dto.Reason, dto.IssuedOn, dto.IsActive));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAnExpiryBeforeTheIssueDay()
    {
        _harness.GrantAccounting();
        var certificate = _harness.AddCertificate(Guid.NewGuid(), "CA", "2025-01-01", "2025-12-31");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUsTaxExemptionCertificateCommand(certificate.Id) { IssuedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)) }, CancellationToken.None));

        Assert.Equal(["expires_on"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingCertificateIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUsTaxExemptionCertificateCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new SaveUsTaxExemptionCertificateCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxExemptionCertificateCommand Create(Guid contact) => new()
    {
        ContactId = Some<Guid?>(contact),
        State = Some<string?>("CA"),
        CertificateNumber = Some<string?>("CERT-9"),
        IssuedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
    };

    private SaveUsTaxExemptionCertificateCommandHandler Handler() => new(_harness.Access, _harness.Certificates, _harness.Ledger.UnitOfWork.Object);
}
