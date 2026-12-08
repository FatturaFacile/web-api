// <copyright file="EbillTransmissionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The grid columns of the transmission log and the date range shared with the dashboard.
/// </summary>
public static class EbillTransmissionListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<EbillTransmission> Columns { get; } = new GridColumnMap<EbillTransmission>()
        .Add("id", t => t.Id)
        .Add("status", t => t.Status)
        .Add("channel_type", t => t.ChannelType)
        .Add("currency", t => t.Currency)
        .Add("recipient_id", t => t.RecipientId)
        .Add("six_transaction_id", t => t.SixTransactionId)
        .Add("attempt_count", t => t.AttemptCount)
        .Add("submission_timestamp", t => t.SubmissionTimestamp)
        .Add("created_at", t => t.CreatedAt);

    /// <summary>
    /// Keeps the transmissions created within the date filters, both days included.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="filter">The validated filters.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<EbillTransmission> CreatedWithin(IQueryable<EbillTransmission> query, EbillTransmissionFilter filter)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(filter);
        if (EbillTransmissionFilterValidator.Date(filter.From) is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(t => t.CreatedAt >= start);
        }

        if (EbillTransmissionFilterValidator.Date(filter.To) is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(t => t.CreatedAt < end);
        }

        return query;
    }
}
