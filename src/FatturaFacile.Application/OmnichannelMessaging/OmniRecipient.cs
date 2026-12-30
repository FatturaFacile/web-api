// <copyright file="OmniRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Who a conversation is with, and optionally the record it is about.</summary>
/// <param name="Phone">The E.164 number; null on Telegram.</param>
/// <param name="ChatId">The Telegram chat.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="EntityType">The type of the linked record.</param>
/// <param name="EntityId">The linked record.</param>
public sealed record OmniRecipient(string? Phone, string? ChatId, Guid? ContactId = null, string? EntityType = null, Guid? EntityId = null)
{
    /// <summary>Keeps the recipient out of logs.</summary>
    /// <returns>The type name.</returns>
    public override string ToString() => nameof(OmniRecipient);
}
