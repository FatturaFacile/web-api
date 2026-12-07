// <copyright file="DeleteUsTaxExemptionCertificateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUsTaxExemptionCertificateCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheCertificate()
    {
        _harness.GrantAccounting();
        var target = _harness.AddCertificate(Guid.NewGuid());
        var kept = _harness.AddCertificate(Guid.NewGuid());

        var result = await Handler().Handle(new DeleteUsTaxExemptionCertificateCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept.Id, Assert.Single(_harness.Certificates.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingCertificateIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUsTaxExemptionCertificateCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUsTaxExemptionCertificateCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUsTaxExemptionCertificateCommandHandler Handler() => new(_harness.Access, _harness.Certificates, _harness.Ledger.UnitOfWork.Object);
}
