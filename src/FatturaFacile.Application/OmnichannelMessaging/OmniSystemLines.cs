// <copyright file="OmniSystemLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Audit lines in a conversation; they never leave the ERP.</summary>
/// <param name="messages">The messages.</param>
/// <param name="translator">The translator.</param>
/// <param name="clock">The clock.</param>
public sealed class OmniSystemLines(IRepository<OmniMessage> messages, ITranslator translator, IDateTimeProvider clock)
{
    /// <summary>Adds a line. The change is not saved.</summary>
    /// <param name="thread">The conversation.</param>
    /// <param name="action">What happened, the last part of the translation key.</param>
    /// <param name="parameters">The values of the text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(OmniConversationThread thread, string action, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(action);
        return AddCoreAsync(thread, action, parameters, cancellationToken);
    }

    private async Task AddCoreAsync(OmniConversationThread thread, string action, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancellationToken)
    {
        var key = "omnichannel.system." + action;
        var body = await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? key;
        var now = clock.UtcNow;
        await messages.AddAsync(
            new OmniMessage
            {
                ThreadId = thread.Id,
                AccountId = thread.AccountId,
                ChannelType = thread.PreferredChannel,
                Direction = OmniMessageDirections.Outbound,
                SenderIdentifier = "system",
                Body = body,
                InteractivePayloadJson = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["action"] = action }),
                DeliveryStatus = OmniDeliveryStatuses.Delivered,
                IsSystem = true,
                QueuedAt = now,
                SentAt = now,
                DeliveredAt = now,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
