// <copyright file="RmaQueueGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// The columns of the queue of returns of the engine a grid request may sort and filter on.
/// </summary>
public static class RmaQueueGridColumns
{
    /// <summary>Gets the column whitelist of the queue.</summary>
    public static GridColumnMap<RmaAuthorization> Map { get; } = new GridColumnMap<RmaAuthorization>()
        .Add("id", r => r.Id)
        .Add("rma_number", r => r.RmaNumber)
        .Add("status", r => r.Status)
        .Add("customer_id", r => r.CustomerId)
        .Add("return_channel", r => r.ReturnChannel)
        .Add("carrier_code", r => r.CarrierCode)
        .Add("tracking_number", r => r.TrackingNumber)
        .Add("fiscal_country", r => r.FiscalCountry)
        .Add("requested_at", r => r.RequestedAt)
        .Add("created_at", r => r.CreatedAt);
}
