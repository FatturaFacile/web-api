// <copyright file="ClosingActorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ClosingActorTests
{
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    [Fact]
    public void Id_IsTheSignedInUser()
    {
        var id = Guid.NewGuid();
        _user.SetupGet(u => u.UserId).Returns(id);

        Assert.Equal(id, new ClosingActor(_user.Object, _clock.Object).Id);
    }

    [Fact]
    public void Id_IsAFreshIdentifierWithoutASignedInUser()
    {
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        var actor = new ClosingActor(_user.Object, _clock.Object);

        var first = actor.Id;

        Assert.NotEqual(Guid.Empty, first);
        Assert.NotEqual(first, actor.Id);
    }

    [Fact]
    public void UtcNow_IsTheClock()
    {
        var now = new DateTime(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        _clock.SetupGet(c => c.UtcNow).Returns(now);

        Assert.Equal(now, new ClosingActor(_user.Object, _clock.Object).UtcNow);
    }
}
