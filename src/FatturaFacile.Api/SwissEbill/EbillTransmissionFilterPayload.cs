// <copyright file="EbillTransmissionFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Transmissions;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The query string filters of the transmission log and the dashboard.
/// </summary>
public static class EbillTransmissionFilterPayload
{
    /// <summary>
    /// Reads the filters; the validator checks their format.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static EbillTransmissionFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new EbillTransmissionFilter
        {
            Status = Value(query, "ebill_status"),
            From = Value(query, "from"),
            To = Value(query, "to"),
            CustomerId = Value(query, "customer_id"),
            InvoiceId = Value(query, "invoice_id"),
            ChannelType = Value(query, "channel_type"),
            Search = Value(query, "search"),
            Page = Value(query, "page"),
            PerPage = Value(query, "per_page"),
        };
    }

    private static string? Value(IQueryCollection query, string name)
    {
        var value = query[name].ToString().Trim();
        return value.Length == 0 ? null : value;
    }
}
