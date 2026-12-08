// <copyright file="RfqPortalAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqPortalAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task OpenAsync_ReturnsTheSessionAndSwitchesToTheTenantOfTheInvitation()
    {
        var (token, rfq, tenant) = await _harness.PublishWithTokenAsync();

        var session = await _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None);

        Assert.Equal(rfq.Id, session.Rfq.Id);
        Assert.Equal(tenant.Id, session.Tenant.Id);
        Assert.Equal(session.Invitation.RfqId, rfq.Id);
        _harness.TenantProvider.Verify(t => t.SetTenant(tenant.Id), Times.Once);
    }

    [Fact]
    public async Task OpenAsync_AcceptsATokenWithSurroundingWhitespace()
    {
        var (token, rfq, _) = await _harness.PublishWithTokenAsync();

        var session = await _harness.Service<RfqPortalAccess>().OpenAsync("  " + token + "\n", CancellationToken.None);

        Assert.Equal(rfq.Id, session.Rfq.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task OpenAsync_RejectsAMissingToken(string? token)
    {
        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
    }

    [Fact]
    public async Task OpenAsync_RejectsAnUnknownToken()
    {
        _ = await _harness.PublishWithTokenAsync();

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(RfqTokens.NewToken(), CancellationToken.None));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
        _harness.TenantProvider.Verify(t => t.SetTenant(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task OpenAsync_RejectsACancelledRfqWithGone()
    {
        var (token, rfq, _) = await _harness.PublishWithTokenAsync();
        _ = await _harness.Send(new CancelRfqCommand(rfq.Id, null));

        var error = await Assert.ThrowsAsync<GoneException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.CancelledCode, error.Code);
    }

    [Fact]
    public async Task OpenAsync_RejectsAnExpiredLinkWithGone()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        _harness.Now = _harness.Now.AddDays(8);

        var error = await Assert.ThrowsAsync<GoneException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.ExpiredCode, error.Code);
    }

    [Fact]
    public async Task OpenAsync_RejectsAnInvitationWithoutAnExpiry()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        ProcurementHarness.SetProperty(_harness.Repository<RfqInvitation>().Items.Single(), nameof(RfqInvitation.TokenExpiresAt), null);

        var error = await Assert.ThrowsAsync<GoneException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.ExpiredCode, error.Code);
    }

    [Fact]
    public async Task OpenAsync_RejectsAnInvitationWithoutATenantAndSwitchesToNone()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        _harness.Repository<RfqInvitation>().Items.Single().AssignTenant(null);

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
        _harness.TenantProvider.Verify(t => t.SetTenant(It.IsAny<Guid?>()), Times.Never);
    }

    [Fact]
    public async Task OpenAsync_RejectsAnInvitationWhoseTenantIsGone()
    {
        var (token, _, tenant) = await _harness.PublishWithTokenAsync();
        _ = _harness.Repository<Tenant>().Items.Remove(tenant);

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Service<RfqPortalAccess>().OpenAsync(token, CancellationToken.None));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
    }
}
