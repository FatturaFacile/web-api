// <copyright file="AcademyErpEventPublisherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyErpEventPublisherTests
{
    private readonly Mock<IPublisher> _publisher = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<ICurrentUserService> _user = new();

    [Fact]
    public async Task Publish_OffersTheEventWithTenantUserAndPayload()
    {
        var tenant = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();
        _tenants.SetupGet(t => t.TenantId).Returns(tenant);
        _user.SetupGet(u => u.UserId).Returns(user);
        AcademyErpEventNotification? seen = null;
        _ = _publisher
            .Setup(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()))
            .Callback<AcademyErpEventNotification, CancellationToken>((n, _) => seen = n)
            .Returns(Task.CompletedTask);

        await Create().PublishAsync(AcademyErpEvents.InvoicePosted, new Dictionary<string, object?> { ["invoice_id"] = 7 }, default);

        Assert.NotNull(seen);
        Assert.Equal((tenant, AcademyErpEvents.InvoicePosted), (seen.TenantId, seen.EventName));
        Assert.Equal(7, seen.Payload.GetProperty("invoice_id").GetInt32());
        Assert.Equal(tenant, seen.Payload.GetProperty("tenant_id").GetGuid());
        Assert.Equal(user, seen.Payload.GetProperty("user_id").GetGuid());
    }

    [Fact]
    public async Task Publish_AcceptsAMissingPayload_AndAnAnonymousCaller()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.CreateVersion7());
        AcademyErpEventNotification? seen = null;
        _ = _publisher
            .Setup(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()))
            .Callback<AcademyErpEventNotification, CancellationToken>((n, _) => seen = n)
            .Returns(Task.CompletedTask);

        await Create().PublishAsync(AcademyErpEvents.JournalPosted, null, default);

        Assert.NotNull(seen);
        Assert.Equal(JsonValueKind.Null, seen.Payload.GetProperty("user_id").ValueKind);
    }

    [Fact]
    public async Task Publish_WithoutATenant_DoesNothing()
    {
        _tenants.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Create().PublishAsync(AcademyErpEvents.JournalPosted, null, default);

        _publisher.Verify(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Publish_SwallowsAFailureOfTheAcademy()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.CreateVersion7());
        _ = _publisher
            .Setup(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        await Create().PublishAsync(AcademyErpEvents.PeriodClosed, null, default);

        _publisher.Verify(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Publish_DoesNotSwallowACancellation()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.CreateVersion7());
        _ = _publisher
            .Setup(p => p.Publish(It.IsAny<AcademyErpEventNotification>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => Create().PublishAsync(AcademyErpEvents.PeriodClosed, null, default));
    }

    [Fact]
    public Task Publish_RejectsABlankEventName() =>
        Assert.ThrowsAnyAsync<ArgumentException>(() => Create().PublishAsync(" ", null, default));

    private AcademyErpEventPublisher Create() =>
        new(_publisher.Object, _tenants.Object, _user.Object, NullLogger<AcademyErpEventPublisher>.Instance);
}
