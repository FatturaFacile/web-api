// <copyright file="NotificationChannelSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>
/// Hands one message to the provider of a channel and writes the outcome on the deliveries it covers. E-mail and WhatsApp
/// use the channels of the company, Telegram the bot of the installation, push the mobile gateway. Nothing is retried.
/// </summary>
/// <param name="dispatcher">The company channels.</param>
/// <param name="channels">The configuration of the company channels.</param>
/// <param name="transport">The transport.</param>
/// <param name="push">The push gateway.</param>
/// <param name="renderer">The e-mail templates.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="store">The settings of the users.</param>
/// <param name="devices">The devices.</param>
/// <param name="deliveries">The register.</param>
/// <param name="webhooks">The webhooks.</param>
/// <param name="webhookSender">The signed webhook posts.</param>
/// <param name="options">The Telegram bot.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The injected collaborators of the channels.")]
public sealed class NotificationChannelSender(
    CommunicationDispatcher dispatcher,
    CommunicationChannelSettings channels,
    ICommunicationTransport transport,
    IMobilePushGateway push,
    NotificationEmailRenderer renderer,
    IMemberDirectory directory,
    NotificationSettingStore store,
    IRepository<NotificationDevice> devices,
    IRepository<NotificationDelivery> deliveries,
    IRepository<NotificationWebhook> webhooks,
    NotificationWebhookSender webhookSender,
    IOptions<TelegramBotOptions> options,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string NoDestination = "The recipient has no address on this channel.";

    private const int MaxErrorLength = 1000;

    /// <summary>Sends one message for deliveries of the same user and channel.</summary>
    /// <param name="batch">The deliveries, tracked or new.</param>
    /// <param name="title">The title.</param>
    /// <param name="text">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(IReadOnlyList<NotificationDelivery> batch, string title, string? text, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return batch.Count == 0 ? Task.CompletedTask : SendCoreAsync(batch, title, text ?? title, cancellationToken);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A broken channel is recorded as a failed delivery and must not stop the others.")]
    private async Task SendCoreAsync(IReadOnlyList<NotificationDelivery> batch, string title, string text, CancellationToken cancellationToken)
    {
        // The claim is saved first, so that a second run does not send the same message.
        foreach (var delivery in batch)
        {
            delivery.Status = NotificationDeliveryStatuses.Sending;
            delivery.AttemptCount++;
            delivery.Error = null;
            delivery.FailedAt = null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        (string? Reference, string? Error) outcome;
        try
        {
            outcome = await HandOverAsync(batch[0], title, text, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            outcome = (null, exception is CryptographicException ? "The channel credentials cannot be read." : "The channel failed.");
        }

        foreach (var delivery in batch)
        {
            delivery.Status = outcome.Error is null ? NotificationDeliveryStatuses.Sent : NotificationDeliveryStatuses.Failed;
            delivery.ProviderReference = outcome.Reference;
            delivery.Error = outcome.Error is { Length: > MaxErrorLength } error ? error[..MaxErrorLength] : outcome.Error;
            delivery.SentAt = outcome.Error is null ? clock.UtcNow : null;
            delivery.FailedAt = outcome.Error is null ? null : clock.UtcNow;
            deliveries.Update(delivery);
        }

        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
    }

    private async Task<(string? Reference, string? Error)> HandOverAsync(NotificationDelivery delivery, string title, string text, CancellationToken cancellationToken)
    {
        var setting = await store.GetAsync(delivery.UserId, create: false, cancellationToken).ConfigureAwait(false);
        switch (delivery.Channel)
        {
            case "mail":
                return await MailAsync(delivery, title, text, cancellationToken).ConfigureAwait(false);
            case "whatsapp" when !string.IsNullOrWhiteSpace(setting.WhatsappNumber):
                var message = new OutboundMessage(CommunicationChannelCodes.WhatsApp, setting.WhatsappNumber, title, title + "\n" + text, delivery.EventKey);
                return await CompanyAsync(message, cancellationToken).ConfigureAwait(false);
            case "telegram" when !string.IsNullOrWhiteSpace(setting.TelegramChatId):
                return await TelegramAsync(setting.TelegramChatId, title, text, cancellationToken).ConfigureAwait(false);
            case "push":
                return await PushAsync(delivery, title, text, cancellationToken).ConfigureAwait(false);
            case NotificationCatalog.WebhookChannel:
                return await WebhookAsync(delivery, title, text, cancellationToken).ConfigureAwait(false);
            default:
                return (null, NoDestination);
        }
    }

    private async Task<(string? Reference, string? Error)> WebhookAsync(NotificationDelivery delivery, string title, string text, CancellationToken cancellationToken)
    {
        var webhook = delivery.WebhookId is { } id ? await webhooks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (webhook?.IsActive != true || webhook.UserId != delivery.UserId)
        {
            return (null, "The webhook does not exist or is inactive.");
        }

        var data = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["user_id"] = delivery.UserId,
            ["notification_id"] = delivery.NotificationId,
            ["category"] = delivery.Category,
            ["title"] = title,
            ["body"] = text,
            ["url"] = delivery.Url,
        };
        var result = await webhookSender.SendAsync(webhook, delivery.EventKey, data, cancellationToken).ConfigureAwait(false);
        return (null, result.Ok ? null : result.Error);
    }

    private async Task<(string? Reference, string? Error)> MailAsync(NotificationDelivery delivery, string title, string text, CancellationToken cancellationToken)
    {
        var accounts = await directory.ListAsync([delivery.UserId], cancellationToken).ConfigureAwait(false);
        if (accounts.Count == 0 || string.IsNullOrWhiteSpace(accounts[0].Email))
        {
            return (null, NoDestination);
        }

        var template = await renderer.FindAsync(delivery.EventKey, CultureInfo.CurrentUICulture.Name, cancellationToken).ConfigureAwait(false);
        var branding = await renderer.BrandingAsync(cancellationToken).ConfigureAwait(false);
        var message = new OutboundMessage(CommunicationChannelCodes.Email, accounts[0].Email, title, text, delivery.EventKey);
        if (template is not null || branding is not null)
        {
            var mail = NotificationEmailRenderer.Render(template, branding, new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["user_name"] = accounts[0].Name,
                ["title"] = title,
                ["message"] = text,
                ["deep_link"] = delivery.Url ?? string.Empty,
            });
            message = message with { Subject = mail.Subject, Body = mail.Html, IsHtml = true };
        }

        return await CompanyAsync(message, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(string? Reference, string? Error)> CompanyAsync(OutboundMessage message, CancellationToken cancellationToken)
    {
        var setting = await channels.FindAsync(message.Channel, cancellationToken).ConfigureAwait(false);
        if (setting is { IsEnabled: false })
        {
            return (null, "The channel is disabled for the company.");
        }

        var log = await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
        return string.Equals(log.Status, DeliveryStatuses.Failed, StringComparison.Ordinal)
            ? (log.ProviderReference, log.Error ?? "The provider refused the message.")
            : (log.ProviderReference, null);
    }

    private async Task<(string? Reference, string? Error)> TelegramAsync(string chat, string title, string text, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.Value.BotToken))
        {
            return (null, "The Telegram bot is not configured.");
        }

        var credentials = new Dictionary<string, string>(StringComparer.Ordinal) { [CommunicationCredentials.BotToken] = options.Value.BotToken };
        var result = await transport.SendAsync(
            new TransportMessage(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, chat, title, title + "\n" + text, credentials),
            cancellationToken).ConfigureAwait(false);
        return string.Equals(result.Status, DeliveryStatuses.Failed, StringComparison.Ordinal)
            ? (result.Reference, result.Error ?? "Telegram refused the message.")
            : (result.Reference, null);
    }

    private async Task<(string? Reference, string? Error)> PushAsync(NotificationDelivery delivery, string title, string text, CancellationToken cancellationToken)
    {
        var userId = delivery.UserId;
        var targets = await devices.ListAsync(d => d.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (targets.Count == 0)
        {
            return (null, NoDestination);
        }

        var data = new Dictionary<string, string>(StringComparer.Ordinal) { ["event_key"] = delivery.EventKey, ["deep_link"] = delivery.Url ?? string.Empty };
        var message = new MobilePushMessage(title, text, data, Category: delivery.Category);
        var accepted = 0;
        foreach (var device in targets)
        {
            accepted += await push.SendAsync("fcm", device.Token, message, cancellationToken).ConfigureAwait(false) ? 1 : 0;
        }

        return accepted > 0 ? (null, null) : (null, "No device accepted the message.");
    }
}
