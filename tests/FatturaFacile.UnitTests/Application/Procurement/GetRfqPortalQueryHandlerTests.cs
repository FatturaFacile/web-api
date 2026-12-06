// <copyright file="GetRfqPortalQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetRfqPortalQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RecordsTheFirstViewAndPresentsThePortal()
    {
        var (token, rfq, tenant) = await _harness.PublishWithTokenAsync();
        _harness.UnitOfWork.Invocations.Clear();

        var dto = await _harness.Send(new GetRfqPortalQuery(token));

        var invitation = _harness.Repository<RfqInvitation>().Items.Single();
        Assert.Equal((InvitationStatuses.Viewed, _harness.Now), (invitation.Status, invitation.FirstViewedAt));
        Assert.Equal(_harness.Now, dto.Invitation.FirstViewedAt);
        Assert.Equal((rfq.Id, tenant.LegalName), (dto.Rfq.Id, dto.BuyerCompany.Name));
        Assert.Equal((true, true), (dto.IsOpen, dto.CanSubmit));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_KeepsTheFirstViewWhenThePortalIsOpenedAgain()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();
        var firstView = _harness.Now;
        _ = await _harness.Send(new GetRfqPortalQuery(token));
        _harness.UnitOfWork.Invocations.Clear();
        _harness.Now = firstView.AddHours(5);

        var dto = await _harness.Send(new GetRfqPortalQuery(token));

        Assert.Equal(firstView, dto.Invitation.FirstViewedAt);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_PassesTheRequestedLanguageOn()
    {
        var (token, _, _) = await _harness.PublishWithTokenAsync();

        var dto = await _harness.Send(new GetRfqPortalQuery(token, "fr"));

        Assert.Equal("fr", dto.PreferredLocale);
    }

    [Fact]
    public async Task Handle_RefusesAnUnknownToken()
    {
        _ = await _harness.PublishWithTokenAsync();

        var error = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new GetRfqPortalQuery(RfqTokens.NewToken())));

        Assert.Equal(RfqPortalAccess.InvalidTokenCode, error.Code);
    }

    [Fact]
    public Task Handle_RefusesAMissingToken() =>
        Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Send(new GetRfqPortalQuery(null)));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<GetRfqPortalQuery, RfqPortalDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
