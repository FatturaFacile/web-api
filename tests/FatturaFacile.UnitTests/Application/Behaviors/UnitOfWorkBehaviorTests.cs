// <copyright file="UnitOfWorkBehaviorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.Behaviors;

public sealed class UnitOfWorkBehaviorTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWorkTransaction> _transaction = new();

    [Fact]
    public async Task Handle_NonTransactionalRequest_CallsNextOnly()
    {
        var behavior = new UnitOfWorkBehavior<GetCompanyQuery, CompanyDto>(_unitOfWork.Object);
        var expected = new CompanyDto();

        var response = await behavior.Handle(new GetCompanyQuery(Guid.NewGuid()), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_TransactionAlreadyActive_CallsNextOnly()
    {
        _unitOfWork.SetupGet(u => u.HasActiveTransaction).Returns(value: true);
        var behavior = new UnitOfWorkBehavior<CreateCompanyCommand, CompanyDto>(_unitOfWork.Object);
        var expected = new CompanyDto();

        var response = await behavior.Handle(new CreateCompanyCommand(), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TransactionalRequest_SavesAndCommits()
    {
        SetupTransaction();
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var behavior = new UnitOfWorkBehavior<CreateCompanyCommand, CompanyDto>(_unitOfWork.Object);
        var expected = new CompanyDto();

        var response = await behavior.Handle(new CreateCompanyCommand(), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        _transaction.Verify(t => t.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_HandlerThrows_DisposesWithoutCommit()
    {
        SetupTransaction();
        var behavior = new UnitOfWorkBehavior<CreateCompanyCommand, CompanyDto>(_unitOfWork.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => behavior.Handle(new CreateCompanyCommand(), _ => throw new InvalidOperationException("boom"), CancellationToken.None));

        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        _transaction.Verify(t => t.DisposeAsync(), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_NullNext_Throws()
    {
        var behavior = new UnitOfWorkBehavior<CreateCompanyCommand, CompanyDto>(_unitOfWork.Object);

        return Assert.ThrowsAsync<ArgumentNullException>(() => behavior.Handle(new CreateCompanyCommand(), null!, CancellationToken.None));
    }

    private void SetupTransaction()
    {
        _unitOfWork.SetupGet(u => u.HasActiveTransaction).Returns(value: false);
        _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(_transaction.Object);
        _transaction.Setup(t => t.DisposeAsync()).Returns(ValueTask.CompletedTask);
    }
}
