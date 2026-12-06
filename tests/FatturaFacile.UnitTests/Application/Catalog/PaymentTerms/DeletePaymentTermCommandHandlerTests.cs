// <copyright file="DeletePaymentTermCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class DeletePaymentTermCommandHandlerTests
{
    private readonly PaymentTerm _term = new("30", "Thirty");
    private readonly PaymentTerm _other = new("60", "Sixty");
    private readonly InMemoryRepository<PaymentTerm> _terms;
    private readonly InMemoryRepository<PaymentTermInstallment> _installments;
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public DeletePaymentTermCommandHandlerTests()
    {
        _terms = new InMemoryRepository<PaymentTerm>(_term, _other);
        _installments = new InMemoryRepository<PaymentTermInstallment>(
            new PaymentTermInstallment(_term.Id, null, 1, 50m, 30),
            new PaymentTermInstallment(_term.Id, null, 2, 50m, 60),
            new PaymentTermInstallment(_other.Id, null, 1, 100m, 60));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingTerm_RemovesTheTermAndItsInstallmentsOnly()
    {
        var result = await CreateHandler().Handle(new DeletePaymentTermCommand(_term.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal([_other], _terms.Items);
        Assert.Equal(_other.Id, Assert.Single(_installments.Items).PaymentTermId);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownTerm_ThrowsNotFoundWithoutSaving()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeletePaymentTermCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
        Assert.Equal(3, _installments.Items.Count);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private DeletePaymentTermCommandHandler CreateHandler() => new(_terms, _installments, _unitOfWork.Object);
}
