// <copyright file="DunningDeliveryResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dispatch;

/// <summary>What a channel did with a <see cref="DunningDelivery"/>.</summary>
/// <param name="Succeeded">Whether the message was handed to the channel.</param>
/// <param name="MessageId">The Message-ID of a certified e-mail, used to match its receipts.</param>
/// <param name="Error">Why the delivery failed.</param>
public sealed record DunningDeliveryResult(bool Succeeded, string? MessageId, string? Error)
{
    /// <summary>Creates the result of a delivery that went out.</summary>
    /// <param name="messageId">The Message-ID of a certified e-mail.</param>
    /// <returns>The result.</returns>
    public static DunningDeliveryResult Delivered(string? messageId = null) => new(Succeeded: true, MessageId: messageId, Error: null);

    /// <summary>Creates the result of a delivery that failed.</summary>
    /// <param name="error">Why.</param>
    /// <returns>The result.</returns>
    public static DunningDeliveryResult Failed(string error) => new(Succeeded: false, MessageId: null, Error: error);
}
