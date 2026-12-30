// <copyright file="NotificationDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>
/// Tells a member about an event: the inbox at once, and every other channel the member can be reached on according to the
/// preferences, the quiet hours, the snooze and the digests. It needs an active company.
/// </summary>
/// <param name="inbox">The inbox.</param>
/// <param name="preferences">The preferences.</param>
/// <param name="store">The settings of the users.</param>
/// <param name="devices">The devices.</param>
/// <param name="webhooks">The webhooks.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="deliveries">The register.</param>
/// <param name="sender">The sender.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The injected collaborators of one dispatch.")]
public sealed class NotificationDispatcher(
    UserNotificationInbox inbox,
    IRepository<UserNotificationPreference> preferences,
    NotificationSettingStore store,
    IRepository<NotificationDevice> devices,
    IRepository<NotificationWebhook> webhooks,
    IMemberDirectory directory,
    IRepository<NotificationDelivery> deliveries,
    NotificationChannelSender sender,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Delivers a notification.</summary>
    /// <param name="dispatch">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DispatchAsync(NotificationDispatch dispatch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        return DispatchCoreAsync(dispatch, cancellationToken);
    }

    private static string Truncate(string value, int length) => value.Length > length ? value[..length] : value;

    private async Task DispatchCoreAsync(NotificationDispatch dispatch, CancellationToken cancellationToken)
    {
        var userId = dispatch.UserId;
        var category = dispatch.Category;
        var title = Truncate(dispatch.Title, 200);
        var body = Truncate(dispatch.Body, 2000);
        var url = dispatch.Url is null ? null : Truncate(dispatch.Url, 500);
        var entry = new UserNotification { UserId = userId, Type = dispatch.EventKey, Category = category, Title = title, Body = body, Url = url };
        await inbox.AddAsync(entry, cancellationToken).ConfigureAwait(false);

        var setting = await store.GetAsync(userId, create: false, cancellationToken).ConfigureAwait(false);
        var chosen = await preferences.ListAsync(p => p.UserId == userId && p.Category == category, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var silenced = NotificationSchedule.SilencedUntil(setting, now);
        var immediate = new List<NotificationDelivery>();
        foreach (var channel in await ReachableAsync(userId, setting, cancellationToken).ConfigureAwait(false))
        {
            var preference = chosen.FirstOrDefault(p => string.Equals(p.Channel, channel, StringComparison.Ordinal));
            var delivery = new NotificationDelivery
            {
                UserId = userId,
                NotificationId = entry.Id,
                EventKey = dispatch.EventKey,
                Category = category,
                Channel = channel,
                Title = title,
                Body = body,
                Url = url,
                DueAt = now,
            };
            if (preference is { Enabled: false })
            {
                delivery.Status = NotificationDeliveryStatuses.SkippedByPreference;
                delivery.DueAt = null;
            }
            else if (preference is not null && !string.Equals(preference.Frequency, NotificationCatalog.Immediate, StringComparison.Ordinal))
            {
                delivery.Digest = true;
                delivery.DueAt = NotificationSchedule.NextDigest(preference.Frequency, setting.Timezone, now);
            }
            else if (silenced is { } until)
            {
                delivery.DueAt = until;
            }
            else
            {
                immediate.Add(delivery);
            }

            await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        }

        // Webhooks are machine endpoints: preferences, quiet hours and digests do not hold them back.
        var hooks = await webhooks.ListAsync(w => w.UserId == userId && w.IsActive, cancellationToken).ConfigureAwait(false);
        foreach (var hook in hooks.Where(w => NotificationWebhookRules.Wants(w, dispatch.EventKey)))
        {
            var delivery = new NotificationDelivery
            {
                UserId = userId,
                NotificationId = entry.Id,
                WebhookId = hook.Id,
                EventKey = dispatch.EventKey,
                Category = category,
                Channel = NotificationCatalog.WebhookChannel,
                Title = title,
                Body = body,
                Url = url,
                DueAt = now,
            };
            immediate.Add(delivery);
            await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var delivery in immediate)
        {
            await sender.SendAsync([delivery], title, dispatch.Detail ?? body, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<List<string>> ReachableAsync(Guid userId, UserNotificationSetting setting, CancellationToken cancellationToken)
    {
        var channels = new List<string>();
        var accounts = await directory.ListAsync([userId], cancellationToken).ConfigureAwait(false);
        if (accounts.Count > 0 && !string.IsNullOrWhiteSpace(accounts[0].Email))
        {
            channels.Add("mail");
        }

        if (await devices.AnyAsync(d => d.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            channels.Add("push");
        }

        if (!string.IsNullOrWhiteSpace(setting.TelegramChatId))
        {
            channels.Add("telegram");
        }

        if (!string.IsNullOrWhiteSpace(setting.WhatsappNumber))
        {
            channels.Add("whatsapp");
        }

        return channels;
    }
}
