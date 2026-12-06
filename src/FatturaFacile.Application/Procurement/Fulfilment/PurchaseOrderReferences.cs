// <copyright file="PurchaseOrderReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Builds the message references of the transmissions and of the reminders (Laravel "PurchaseOrderDispatchService" and
/// "OverdueOrderReminderService"): a prefix, the order number and a random token.
/// </summary>
public static class PurchaseOrderReferences
{
    /// <summary>
    /// The length of the random token of a dispatch reference.
    /// </summary>
    public const int DispatchTokenLength = 8;

    /// <summary>
    /// The length of the random token of a reminder reference.
    /// </summary>
    public const int ReminderTokenLength = 6;

    /// <summary>
    /// Builds the reference of a transmission, for example "EMAIL-PO-2026-0001-9F3A1C7B".
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <param name="orderNumber">The number of the order.</param>
    /// <returns>The reference.</returns>
    public static string Dispatch(string channel, string orderNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);
        ArgumentException.ThrowIfNullOrWhiteSpace(orderNumber);
        return channel.ToUpperInvariant() + "-" + orderNumber + "-" + Token(DispatchTokenLength);
    }

    /// <summary>
    /// Builds the reference of a reminder, for example "REM-PO-2026-0001-2-1A2B3C".
    /// </summary>
    /// <param name="orderNumber">The number of the order.</param>
    /// <param name="level">The level of the reminder.</param>
    /// <returns>The reference.</returns>
    public static string Reminder(string orderNumber, int level)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderNumber);
        return "REM-" + orderNumber + "-" + level.ToString(CultureInfo.InvariantCulture) + "-" + Token(ReminderTokenLength);
    }

    private static string Token(int length) => Convert.ToHexString(RandomNumberGenerator.GetBytes((length + 1) / 2))[..length];
}
