// <copyright file="NotificationWebhookRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Platform.RecycleBin;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Platform;

/// <summary>Tests of the webhook subscriptions and the recycle bin catalog.</summary>
public sealed class NotificationWebhookRulesTests
{
    /// <summary>An empty subscription stands for every event; otherwise only the listed ones match.</summary>
    [Fact]
    public void Wants_FollowsTheSubscription()
    {
        var every = new NotificationWebhook { EventKeysJson = NotificationWebhookRules.Serialize([]) };
        var one = new NotificationWebhook { EventKeysJson = NotificationWebhookRules.Serialize(["a", "a"]) };

        Assert.True(NotificationWebhookRules.Wants(every, "b"));
        Assert.True(NotificationWebhookRules.Wants(one, "a"));
        Assert.False(NotificationWebhookRules.Wants(one, "b"));
        Assert.Equal("a", Assert.Single(NotificationWebhookRules.EventKeys(one)));
    }

    /// <summary>Invoices are kept, unknown types are not handled.</summary>
    [Fact]
    public void Catalog_KeepsInvoices()
    {
        Assert.True(RecycleBinCatalog.IsPurgeable(RecycleBinCatalog.Contacts));
        Assert.False(RecycleBinCatalog.IsPurgeable(RecycleBinCatalog.Invoices));
        Assert.False(RecycleBinCatalog.IsPurgeable("users"));
        Assert.False(RecycleBinCatalog.Has("users"));
    }
}
