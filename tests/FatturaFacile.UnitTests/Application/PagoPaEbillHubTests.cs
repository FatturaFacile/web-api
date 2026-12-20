// <copyright file="PagoPaEbillHubTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the eBill hub that the in-process eBill gateway cannot reach over HTTP.</summary>
public sealed class PagoPaEbillHubTests
{
    private static readonly DateTime Moment = new(2026, 3, 5, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>The hub shows the lifecycle of a transmission with its own statuses, and the fallback comes first.</summary>
    [Fact]
    public void HubStatus_FollowsTheLifecycleOfTheTransmission()
    {
        var flow = new SwissEbillFlow();
        var queued = flow.AddTransmission(EbillTransmissionStatuses.Queued);
        var transmitted = flow.AddTransmission(EbillTransmissionStatuses.Transmitted, "TX-2");
        var delivered = flow.AddTransmission(EbillTransmissionStatuses.DeliveredToEbanking, "TX-3");
        var viewed = flow.AddTransmission(EbillTransmissionStatuses.DeliveredToEbanking, "TX-4");
        viewed.RecordViewed(Moment);
        viewed.RecordViewed(Moment.AddHours(1));
        var approved = flow.AddTransmission(EbillTransmissionStatuses.ApprovedByDebtor, "TX-5");
        var paid = flow.AddTransmission(EbillTransmissionStatuses.PaidReconciled, "TX-6");
        var rejected = flow.AddTransmission(EbillTransmissionStatuses.RejectedByDebtor, "TX-7");
        var failed = flow.AddTransmission(EbillTransmissionStatuses.FailedTechnical, "TX-8");
        var fallback = flow.AddTransmission(EbillTransmissionStatuses.Queued, "TX-9");
        fallback.RecordFallback(EbillFallbackChannels.Both, "FB-1", Moment);

        Assert.Equal(HubTransmissionStatuses.Queued, HubTransmissionStatuses.Of(queued));
        Assert.Equal(HubTransmissionStatuses.Submitted, HubTransmissionStatuses.Of(transmitted));
        Assert.Equal(HubTransmissionStatuses.DeliveredToEbanking, HubTransmissionStatuses.Of(delivered));
        Assert.Equal(HubTransmissionStatuses.Viewed, HubTransmissionStatuses.Of(viewed));
        Assert.Equal(Moment, viewed.ViewedAt);
        Assert.Equal(HubTransmissionStatuses.ApprovedForPayment, HubTransmissionStatuses.Of(approved));
        Assert.Equal(HubTransmissionStatuses.Paid, HubTransmissionStatuses.Of(paid));
        Assert.Equal(HubTransmissionStatuses.Rejected, HubTransmissionStatuses.Of(rejected));
        Assert.Equal(HubTransmissionStatuses.Queued, HubTransmissionStatuses.Of(failed));
        Assert.Equal(HubTransmissionStatuses.FallbackTriggered, HubTransmissionStatuses.Of(fallback));
        Assert.Equal("FB-1", fallback.FallbackReference);
        Assert.Equal(EbillFallbackChannels.Both, fallback.FallbackMethod);
        Assert.Throws<ArgumentNullException>(() => HubTransmissionStatuses.Of(null!));
    }

    /// <summary>A fallback needs a channel and a reference, and a transmission keeps the biller profile that sends it.</summary>
    [Fact]
    public void Transmission_RecordsTheBillerProfileAndRefusesAnEmptyFallback()
    {
        var flow = new SwissEbillFlow();
        var transmission = flow.AddTransmission(EbillTransmissionStatuses.Queued);
        var profile = Guid.CreateVersion7();

        transmission.AssignBillerProfile(profile);

        Assert.Equal(profile, transmission.BillerProfileId);
        Assert.Throws<ArgumentException>(() => transmission.RecordFallback(" ", "FB-1", Moment));
        Assert.Throws<ArgumentException>(() => transmission.RecordFallback(EbillFallbackChannels.EmailQrBill, string.Empty, Moment));
    }

    /// <summary>The list of the values of the hub is complete.</summary>
    [Fact]
    public void Values_AreComplete()
    {
        Assert.Equal(2, EbillNetworks.All.Count);
        Assert.Equal(3, EbillFallbackChannels.All.Count);
        Assert.Equal(4, EbillSubscriptionStatuses.All.Count);
        Assert.Equal(8, HubTransmissionStatuses.All.Count);
        Assert.Equal("/api/v1/webhooks/ebill-hub/slug", EbillHubWebhooks.PathOf("slug"));
        Assert.Equal(24, new PagoPaEbillHubOptions().LookupCacheHours);
    }

    /// <summary>Only a customer who is subscribed with an account can receive an eBill.</summary>
    [Fact]
    public void CanReceive_NeedsAnActiveSubscriptionWithAnAccount()
    {
        Assert.False(EbillHubTransmissionFactory.CanReceive(null));
        Assert.False(EbillHubTransmissionFactory.CanReceive(new EbillRecipientSubscription { SubscriptionStatus = EbillSubscriptionStatuses.Blocked, EbillAccountId = "41" }));
        Assert.False(EbillHubTransmissionFactory.CanReceive(new EbillRecipientSubscription { SubscriptionStatus = EbillSubscriptionStatuses.Active }));
        Assert.True(EbillHubTransmissionFactory.CanReceive(new EbillRecipientSubscription { SubscriptionStatus = EbillSubscriptionStatuses.Active, EbillAccountId = "41" }));
    }

    /// <summary>A biller profile becomes the gateway target and the issuer the payload builder reads; neither is stored.</summary>
    [Fact]
    public void Connection_BuildsTheTargetAndTheIssuerOfAProfile()
    {
        var flow = new SwissEbillFlow();
        var profile = new EbillBillerProfile
        {
            BillerId = "4100 0000 0000 0000 4",
            BillerName = "Biller",
            ApiBaseUrl = "https://api.example.ch",
            ClientId = "client",
            ClientSecret = SwissEbillHarness.Prefix + "secret",
            PrivateKeyPem = null,
            WebhookSlug = "slug",
            AttachCourtesyPdf = false,
        };

        var target = EbillBillerConnection.Target(profile, flow.Eb.Secrets.Object);
        var issuer = EbillBillerConnection.Issuer(profile);

        Assert.Equal("secret", target.ClientSecret);
        Assert.Equal(string.Empty, target.PrivateKeyPem);
        Assert.Equal("https://api.example.ch", target.ApiBaseUrl);
        Assert.Equal("41000000000000004", issuer.BillerId);
        Assert.True(issuer.EbillEnabled);
        Assert.False(issuer.AttachCourtesyPdf);
        Assert.Throws<ArgumentNullException>(() => EbillBillerConnection.Target(null!, flow.Eb.Secrets.Object));
        Assert.Throws<ArgumentNullException>(() => EbillBillerConnection.Issuer(null!));
    }

    /// <summary>A gateway that refuses an invoice leaves the transmission failed with the code of the gateway, and a sandbox that is switched off leaves its own code.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Delivery_RecordsTheFailureOfTheGateway()
    {
        var flow = new SwissEbillFlow();
        var profile = Profile();
        var refused = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var switchedOff = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var ok = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var delivery = new EbillHubDelivery(flow.Eb.Resolver.Object, flow.Eb.Secrets.Object, flow.Lifecycle, flow.Eb.UnitOfWork.Object);
        _ = flow.Eb.Gateway.Setup(g => g.SubmitAsync(It.IsAny<EbillGatewayTarget>(), It.Is<EbillSubmission>(s => s.IdempotencyKey == refused.IdempotencyKey), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("The network is down.", 503, "network_down"));
        _ = flow.Eb.Gateway.Setup(g => g.SubmitAsync(It.IsAny<EbillGatewayTarget>(), It.Is<EbillSubmission>(s => s.IdempotencyKey == switchedOff.IdempotencyKey), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new BusinessRuleViolationException("sandbox_not_allowed", "The sandbox is off."));

        await delivery.DeliverAsync(refused, profile, "INV-1");
        await delivery.DeliverAsync(switchedOff, profile, "INV-1");
        await delivery.DeliverAsync(ok, profile, "INV-1");

        Assert.Equal(EbillTransmissionStatuses.FailedTechnical, refused.Status);
        Assert.Equal("network_down", refused.ErrorCode);
        Assert.Equal(1, refused.AttemptCount);
        Assert.Equal(EbillTransmissionStatuses.FailedTechnical, switchedOff.Status);
        Assert.Equal("sandbox_not_allowed", switchedOff.ErrorCode);
        Assert.Equal(EbillTransmissionStatuses.Transmitted, ok.Status);
        Assert.NotNull(ok.SixTransactionId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => delivery.DeliverAsync(null!, profile, "INV-1"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => delivery.DeliverAsync(ok, null!, "INV-1"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => delivery.DeliverAsync(ok, profile, null!));
    }

    /// <summary>A gateway failure without a code is recorded with the generic code.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Delivery_UsesTheGenericCodeWhenTheGatewayGivesNone()
    {
        var flow = new SwissEbillFlow();
        var transmission = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var delivery = new EbillHubDelivery(flow.Eb.Resolver.Object, flow.Eb.Secrets.Object, flow.Lifecycle, flow.Eb.UnitOfWork.Object);
        _ = flow.Eb.Gateway.Setup(g => g.SubmitAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<EbillSubmission>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("Unreadable answer."));

        await delivery.DeliverAsync(transmission, Profile(), "INV-1");

        Assert.Equal("gateway_error", transmission.ErrorCode);
    }

    /// <summary>The synchronization applies what the network reports, ignores what it already knows, and counts what it cannot apply.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Synchronizer_AppliesIgnoresAndCounts()
    {
        var flow = new SwissEbillFlow();
        var profile = Profile();
        var billers = new InMemoryRepository<EbillBillerProfile>(profile);
        var updated = Open(flow, profile, EbillTransmissionStatuses.Transmitted, "TX-A");
        var duplicate = Open(flow, profile, EbillTransmissionStatuses.DeliveredToEbanking, "TX-B");
        var conflicting = Open(flow, profile, EbillTransmissionStatuses.ApprovedByDebtor, "TX-C");
        var unreachable = Open(flow, profile, EbillTransmissionStatuses.Transmitted, "TX-D");
        _ = Open(flow, Profile(), EbillTransmissionStatuses.Transmitted, "TX-E");
        var settled = flow.AddTransmission(EbillTransmissionStatuses.PaidReconciled, "TX-F");
        settled.AssignBillerProfile(profile.Id);
        Reports(flow, "TX-A", new EbillNotification("e1", EbillNotificationTypes.Delivered, "TX-A", Moment), new EbillNotification("e2", EbillNotificationTypes.Approved, "TX-A", Moment.AddMinutes(2)));
        Reports(flow, "TX-B", new EbillNotification("e3", EbillNotificationTypes.Delivered, "TX-B", Moment));
        Reports(flow, "TX-C", new EbillNotification("e4", EbillNotificationTypes.Cancelled, "TX-C", Moment));
        _ = flow.Eb.Gateway.Setup(g => g.FetchStatusAsync(It.IsAny<EbillGatewayTarget>(), "TX-D", It.IsAny<CancellationToken>())).ThrowsAsync(new EbillGatewayException("Down."));
        var synchronizer = new EbillHubSynchronizer(flow.Transmissions, new EbillBillerStore(billers), flow.Eb.Resolver.Object, flow.Eb.Secrets.Object, flow.Lifecycle, flow.Eb.UnitOfWork.Object);

        var result = await synchronizer.SyncAsync(CancellationToken.None);

        Assert.Equal(new EbillHubSyncDto(Checked: 5, Updated: 1, Failed: 3), result);
        Assert.Equal(EbillTransmissionStatuses.ApprovedByDebtor, updated.Status);
        Assert.Equal(EbillTransmissionStatuses.DeliveredToEbanking, duplicate.Status);
        Assert.Equal(EbillTransmissionStatuses.ApprovedByDebtor, conflicting.Status);
        Assert.Equal(EbillTransmissionStatuses.Transmitted, unreachable.Status);
        flow.Eb.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>Every handler refuses a missing request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Handlers_RefuseAMissingRequest()
    {
        var store = new EbillBillerStore(new InMemoryRepository<EbillBillerProfile>());
        var presenter = new EbillBillerPresenter(null!, null!);
        var reader = new EbillHubTransmissionReader(null!, null!, null!, null!);
        var factory = new EbillHubTransmissionFactory(null!, null!, null!, null!, null!);

        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListEbillBillersQueryHandler(null!, null!, presenter).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetEbillBillerQueryHandler(store, presenter).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SaveEbillBillerCommandHandler(store, null!, null!, null!, presenter, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteEbillBillerCommandHandler(store, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new TestEbillBillerConnectionCommandHandler(store, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetEbillHubDictionaryQueryHandler(null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListEbillRecipientsQueryHandler(null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetEbillRecipientByCustomerQueryHandler(null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new LookupEbillRecipientCommandHandler(store, null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListEbillHubTransmissionsQueryHandler(null!, null!, reader).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListEbillHubTransmissionsByInvoiceQueryHandler(null!, null!, reader).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DispatchEbillCommandHandler(null!, reader).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SyncEbillTransmissionsCommandHandler(null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => presenter.PresentAsync((IReadOnlyCollection<EbillBillerProfile>)null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => presenter.PresentAsync((EbillBillerProfile)null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PresentAsync((IReadOnlyCollection<EbillTransmission>)null!, withEvents: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PresentAsync((EbillTransmission)null!, withEvents: false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => factory.BuildNetworkAsync(null!, Profile(), new EbillRecipientSubscription(), "key", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => factory.BuildNetworkAsync(new EbillInvoiceData(new SwissEbillFlow().Invoice, [], null, null, null), Profile(), null!, "key", CancellationToken.None));
    }

    /// <summary>A fallback records the channel of the profile, with the reason, in the trail.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fallback_RecordsTheChannelAndTheReason()
    {
        var flow = new SwissEbillFlow();
        var transmission = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var profile = Profile();
        profile.FallbackChannel = EbillFallbackChannels.PostalMod190;
        var fallback = new EbillHubFallback(flow.Lifecycle, flow.Eb.Clock.Object);

        await fallback.ExecuteAsync(transmission, profile, EbillHubFallback.NotSubscribed, CancellationToken.None);

        Assert.Equal(EbillFallbackChannels.PostalMod190, transmission.FallbackMethod);
        Assert.StartsWith("FB-", transmission.FallbackReference, StringComparison.Ordinal);
        Assert.Equal(flow.Eb.Now, transmission.FallbackExecutedAt);
        var entry = Assert.Single(flow.Events.Items);
        Assert.Equal("fallback_triggered", entry.EventType);
        await Assert.ThrowsAsync<ArgumentException>(() => fallback.ExecuteAsync(transmission, profile, " ", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => fallback.ExecuteAsync(null!, profile, EbillHubFallback.Forced, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => fallback.ExecuteAsync(transmission, null!, EbillHubFallback.Forced, CancellationToken.None));
    }

    private static EbillBillerProfile Profile()
    {
        var profile = new EbillBillerProfile { BillerId = SwissEbillFlow.BillerId, BillerName = "Biller", WebhookSlug = Guid.NewGuid().ToString("N") };
        profile.AssignTenant(Guid.CreateVersion7());
        return profile;
    }

    private static EbillTransmission Open(SwissEbillFlow flow, EbillBillerProfile profile, string status, string transaction)
    {
        var transmission = flow.AddTransmission(status, transaction);
        transmission.AssignBillerProfile(profile.Id);
        return transmission;
    }

    private static void Reports(SwissEbillFlow flow, string transaction, params EbillNotification[] notifications) =>
        flow.Eb.Gateway.Setup(g => g.FetchStatusAsync(It.IsAny<EbillGatewayTarget>(), transaction, It.IsAny<CancellationToken>())).ReturnsAsync(notifications);
}
