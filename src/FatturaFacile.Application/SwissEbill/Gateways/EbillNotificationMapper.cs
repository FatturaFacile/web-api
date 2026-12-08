// <copyright file="EbillNotificationMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// Maps the loosely named fields of a gateway notification (Laravel "GatewayPayloadMapper").
/// </summary>
public static class EbillNotificationMapper
{
    private static readonly Dictionary<string, string> Types = new(StringComparer.OrdinalIgnoreCase)
    {
        ["delivered"] = EbillNotificationTypes.Delivered,
        ["delivered_to_ebanking"] = EbillNotificationTypes.Delivered,
        ["received"] = EbillNotificationTypes.Delivered,
        ["approved"] = EbillNotificationTypes.Approved,
        ["payment_approved"] = EbillNotificationTypes.Approved,
        ["rejected"] = EbillNotificationTypes.Rejected,
        ["declined"] = EbillNotificationTypes.Rejected,
        ["settled"] = EbillNotificationTypes.Settled,
        ["paid"] = EbillNotificationTypes.Settled,
        ["failed"] = EbillNotificationTypes.Failed,
        ["error"] = EbillNotificationTypes.Failed,
        ["cancelled"] = EbillNotificationTypes.Cancelled,
        ["recalled"] = EbillNotificationTypes.Cancelled,
    };

    /// <summary>
    /// Reads a notification.
    /// </summary>
    /// <param name="data">The raw event.</param>
    /// <param name="fallbackTransactionId">The transaction of a status request.</param>
    /// <param name="now">The instant used when the event carries none.</param>
    /// <returns>The notification, or <see langword="null"/> when the type, transaction or event id is missing or unknown.</returns>
    public static EbillNotification? Map(JsonObject data, string? fallbackTransactionId, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(data);
        var rawType = Pick(data, "type", "eventType", "event_type", "status");
        var transaction = Pick(data, "six_transaction_id", "sixTransactionId", "transaction_id", "transactionId") ?? fallbackTransactionId;
        var eventId = Pick(data, "event_id", "eventId", "id");
        if (rawType is null || !Types.TryGetValue(rawType, out var type) || string.IsNullOrEmpty(transaction) || eventId is null)
        {
            return null;
        }

        var payDate = Instant(Pick(data, "scheduled_payment_date", "scheduledPaymentDate", "paymentDate", "payment_date"));
        return new EbillNotification(eventId, type, transaction, Instant(Pick(data, "occurred_at", "occurredAt", "timestamp")) ?? now)
        {
            ScheduledPaymentDate = payDate is { } date ? DateOnly.FromDateTime(date) : null,
            RejectionCode = Pick(data, "rejection_code", "rejectionCode", "reasonCode"),
            RejectionReason = Pick(data, "rejection_reason", "rejectionReason", "reasonText", "comment"),
            ErrorCode = Pick(data, "error_code", "errorCode"),
            ErrorDetails = Pick(data, "error_details", "errorDetails", "errorMessage"),
            SettlementReference = Pick(data, "settlement_reference", "settlementReference"),
        };
    }

    /// <summary>
    /// Reads the first of some fields that carries a scalar value.
    /// </summary>
    /// <param name="data">The object.</param>
    /// <param name="names">The field names.</param>
    /// <returns>The trimmed text, or <see langword="null"/>.</returns>
    public static string? Pick(JsonObject data, params ReadOnlySpan<string> names)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var name in names)
        {
            if (data.TryGetPropertyValue(name, out var node) && node is JsonValue value)
            {
                var text = (value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : value.ToJsonString()).Trim();
                if (text.Length > 0)
                {
                    return text;
                }
            }
        }

        return null;
    }

    private static DateTime? Instant(string? value) =>
        long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            ? FromUnixSeconds(seconds)
            : FromText(value);

    private static DateTime? FromUnixSeconds(long seconds) =>
        seconds <= DateTimeOffset.MaxValue.ToUnixTimeSeconds() ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime : null;

    private static DateTime? FromText(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : null;
}
