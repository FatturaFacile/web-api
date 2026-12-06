// <copyright file="VerifyRfqPortalTokenQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class VerifyRfqPortalTokenQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheInvitationOfAValidToken()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();

        var invitation = await _harness.Send(new VerifyRfqPortalTokenQuery(token));

        Assert.Equal(_harness.Repository<RfqInvitation>().Items.Single().Id, invitation);
    }

    [Fact]
    public Task Handle_RejectsAnInvalidToken() =>
        Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new VerifyRfqPortalTokenQuery("nope")));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<VerifyRfqPortalTokenQuery, Guid>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
