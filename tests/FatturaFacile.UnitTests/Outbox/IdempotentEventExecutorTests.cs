// <copyright file="IdempotentEventExecutorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class IdempotentEventExecutorTests
{
    private readonly Mock<IRepository<InboxMessage>> _inbox = new();

    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private int _effects;

    [Fact]
    public async Task ExecuteOnce_JoinsTheTransactionOfTheCaller()
    {
        _ = _unitOfWork.Setup(u => u.HasActiveTransaction).Returns(true);

        var executed = await ExecuteAsync();

        Assert.True(executed);
        Assert.Equal(1, _effects);
        _unitOfWork.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteOnce_DoesNothingWhenAConcurrentDeliveryWroteTheRecordFirst()
    {
        var transaction = new Mock<IUnitOfWorkTransaction>();
        _ = _unitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(transaction.Object);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new UniqueConstraintViolationException());

        var executed = await ExecuteAsync();

        Assert.False(executed);
        Assert.Equal(0, _effects);
        transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteOnce_SkipsAnEventThatWasProcessed()
    {
        _ = _inbox.Setup(i => i.AnyAsync(It.IsAny<Expression<Func<InboxMessage, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var executed = await ExecuteAsync();

        Assert.False(executed);
        Assert.Equal(0, _effects);
    }

    [Fact]
    public void Exceptions_CarryWhatTheyAreGiven()
    {
        var cause = new InvalidOperationException("cause");

        Assert.Equal(422, new OutboxProblemException().Status);
        Assert.Equal("refused", new OutboxProblemException("refused").Message);
        Assert.Same(cause, new OutboxProblemException("refused", cause).InnerException);
        Assert.Equal(404, new OutboxProblemException(404, "outbox.test", "missing").Status);
        Assert.NotNull(new UnsupportedEventVersionException().Message);
        Assert.Equal("too new", new UnsupportedEventVersionException("too new").Message);
        Assert.Same(cause, new UnsupportedEventVersionException("too new", cause).InnerException);
    }

    private Task<bool> ExecuteAsync() => new IdempotentEventExecutor(_inbox.Object, _unitOfWork.Object, TimeProvider.System).ExecuteOnceAsync(
        Guid.CreateVersion7(),
        Guid.CreateVersion7(),
        "ledger",
        _ =>
        {
            _effects++;
            return Task.CompletedTask;
        },
        CancellationToken.None);
}
