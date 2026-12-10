// <copyright file="WebhookReplayGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Ecommerce.Webhooks;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.Ecommerce;

/// <summary>
/// The replay protection of the shop webhooks.
/// </summary>
public sealed class WebhookReplayGuardTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Channel = Guid.NewGuid();

    private readonly MemoryClaims _store = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IEcommerceDriver> _driver = new();
    private readonly EcommerceOptions _options = new();

    public WebhookReplayGuardTests()
    {
        _ = _clock.Setup(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public void FirstDelivery_IsAccepted_AndItsReplayIsNot()
    {
        var first = Guard().Claim(Channel, _driver.Object, Call("body"));
        var replay = Guard().Claim(Channel, _driver.Object, Call("body"));

        Assert.Equal(WebhookClaimStatuses.Accepted, first.Status);
        Assert.Single(first.Keys);
        Assert.Equal(WebhookClaimStatuses.Replayed, replay.Status);
        Assert.Empty(replay.Keys);
    }

    [Fact]
    public void DeliveryIdentifier_IsClaimedAsWell()
    {
        _ = _driver.Setup(d => d.WebhookDeliveryId(It.IsAny<EcommerceWebhookCall>())).Returns("delivery-1");

        var first = Guard().Claim(Channel, _driver.Object, Call("one"));
        var retry = Guard().Claim(Channel, _driver.Object, Call("two"));

        Assert.Equal(2, first.Keys.Count);
        Assert.Equal(WebhookClaimStatuses.Replayed, retry.Status);
        Assert.Single(_store.Keys, k => k.Contains(":body:", StringComparison.Ordinal));
    }

    [Fact]
    public void ReplayedDelivery_ReleasesTheKeysItClaimedOnTheWay()
    {
        _ = _driver.Setup(d => d.WebhookDeliveryId(It.IsAny<EcommerceWebhookCall>())).Returns("delivery-2");
        _ = Guard().Claim(Channel, _driver.Object, Call("one"));

        var changedBody = Guard().Claim(Channel, _driver.Object, Call("different"));

        Assert.Equal(WebhookClaimStatuses.Replayed, changedBody.Status);
        Assert.Equal(2, _store.Keys.Count);
    }

    [Fact]
    public void Release_AllowsTheDeliveryToBeRetried()
    {
        var first = Guard().Claim(Channel, _driver.Object, Call("body"));

        Guard().Release(first.Keys);
        var retry = Guard().Claim(Channel, _driver.Object, Call("body"));

        Assert.Equal(WebhookClaimStatuses.Accepted, retry.Status);
    }

    [Fact]
    public void ChannelsDoNotShareClaims()
    {
        _ = Guard().Claim(Channel, _driver.Object, Call("body"));

        var other = Guard().Claim(Guid.NewGuid(), _driver.Object, Call("body"));

        Assert.Equal(WebhookClaimStatuses.Accepted, other.Status);
    }

    [Theory]
    [InlineData(-3, WebhookClaimStatuses.Accepted)]
    [InlineData(-200_000, WebhookClaimStatuses.Expired)]
    [InlineData(200_000, WebhookClaimStatuses.Expired)]
    public void TriggeredAt_MustBeWithinTheTolerance(int offsetSeconds, string expected)
    {
        _ = _driver.Setup(d => d.WebhookTriggeredAt(It.IsAny<EcommerceWebhookCall>())).Returns(Now.AddSeconds(offsetSeconds));

        var claim = Guard().Claim(Channel, _driver.Object, Call("body"));

        Assert.Equal(expected, claim.Status);
    }

    [Fact]
    public void ToleranceAndTimeToLive_HaveAMinimum()
    {
        _options.WebhookToleranceSeconds = 1;
        _options.WebhookDedupeTtlSeconds = 1;
        _ = _driver.Setup(d => d.WebhookTriggeredAt(It.IsAny<EcommerceWebhookCall>())).Returns(Now.AddSeconds(-30));

        var claim = Guard().Claim(Channel, _driver.Object, Call("body"));

        Assert.Equal(WebhookClaimStatuses.Accepted, claim.Status);
        Assert.Equal(TimeSpan.FromSeconds(60), _store.LastTimeToLive);
    }

    private static EcommerceWebhookCall Call(string body) =>
        new(System.Text.Encoding.UTF8.GetBytes(body), new Dictionary<string, string>(StringComparer.Ordinal));

    private WebhookReplayGuard Guard() => new(_store, Options.Create(_options), _clock.Object);

    private sealed class MemoryClaims : IWebhookClaimStore
    {
        private readonly HashSet<string> _keys = [with(StringComparer.Ordinal)];

        public IReadOnlySet<string> Keys => _keys;

        public TimeSpan LastTimeToLive { get; private set; }

        public bool TryClaim(string key, TimeSpan timeToLive)
        {
            LastTimeToLive = timeToLive;
            return _keys.Add(key);
        }

        public void Release(string key) => _ = _keys.Remove(key);
    }
}
