// <copyright file="OutboxBehaviorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class OutboxBehaviorTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private readonly DomainEventCollector _events = new(new ServiceCollection().BuildServiceProvider());

    [Fact]
    public async Task Handle_SavesTheEventsTheHandlerLeftPending()
    {
        var behavior = new OutboxBehavior<Request, int>(_events, _unitOfWork.Object);

        var response = await behavior.Handle(new Request(), Handler(() => _events.Collect(OutboxSamples.Invoice())), CancellationToken.None);

        Assert.Equal(1, response);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DoesNotSaveWithoutNewEvents()
    {
        _events.Collect(OutboxSamples.Invoice());
        var behavior = new OutboxBehavior<Request, int>(_events, _unitOfWork.Object);

        _ = await behavior.Handle(new Request(), Handler(() => { }), CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        Assert.Single(_events.Pending);
    }

    [Fact]
    public async Task Handle_ForgetsTheEventsOfAFailedHandler()
    {
        _events.Collect(OutboxSamples.Invoice());
        var behavior = new OutboxBehavior<Request, int>(_events, _unitOfWork.Object);
        var handler = Handler(() =>
        {
            _events.Collect(OutboxSamples.Stock());
            throw new InvalidOperationException("boom");
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() => behavior.Handle(new Request(), handler, CancellationToken.None));

        Assert.Single(_events.Pending);
    }

    private static RequestHandlerDelegate<int> Handler(Action action) => _ =>
    {
        action();
        return Task.FromResult(1);
    };

    private sealed record Request : IRequest<int>;
}
