// <copyright file="OmniDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>Delivery states and opt-out keywords.</summary>
public sealed class OmniDeliveryTests
{
    /// <summary>States move forward only and stamp their times.</summary>
    [Fact]
    public void States_OnlyMoveForward()
    {
        var at = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc);
        var message = new OmniMessage { DeliveryStatus = OmniDeliveryStatuses.Queued };

        Assert.True(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Read, at));
        Assert.False(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Sent, at));
        Assert.False(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Failed, at));
        Assert.True(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Replied, at));
        Assert.Equal((at, at, at, at), (message.SentAt, message.DeliveredAt, message.ReadAt, message.RepliedAt));
    }

    /// <summary>A failure keeps a bounded reason, and a fallback is not undone by it.</summary>
    [Fact]
    public void Failure_KeepsItsReason()
    {
        var message = new OmniMessage { DeliveryStatus = OmniDeliveryStatuses.Sent };

        Assert.True(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Failed, DateTime.UtcNow, new string('x', 1200)));
        Assert.Equal(1000, message.FailureReason!.Length);

        message.DeliveryStatus = OmniDeliveryStatuses.FallbackTriggered;

        Assert.False(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Failed, DateTime.UtcNow));
        Assert.True(OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Delivered, DateTime.UtcNow));
        Assert.Null(message.FailureReason);
    }

    /// <summary>Only a whole keyword opts out.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">Whether it opts out.</param>
    [Theory]
    [InlineData("stop", true)]
    [InlineData(" STOP! ", true)]
    [InlineData("Arrêt", true)]
    [InlineData("basta", true)]
    [InlineData("please stop by tomorrow", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Keywords_MatchTheWholeText(string? text, bool expected) =>
        Assert.Equal(expected, OmniOptOutKeywords.Matches(text, ["BASTA"]));
}
