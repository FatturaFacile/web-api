// <copyright file="StorePortalTicketPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/tickets when submitted as JSON.
/// </summary>
/// <param name="Kind">The support request kind.</param>
/// <param name="Subject">The ticket subject.</param>
/// <param name="Description">The ticket description.</param>
/// <param name="InvoiceId">Optional linked invoice identifier.</param>
/// <param name="OrderId">Optional linked sales order identifier.</param>
/// <param name="DdtId">Optional linked delivery note identifier.</param>
public sealed record StorePortalTicketPayload(
    string? Kind,
    string? Subject,
    string? Description,
    [property: JsonPropertyName("invoice_id")] Guid? InvoiceId = null,
    [property: JsonPropertyName("order_id")] Guid? OrderId = null,
    [property: JsonPropertyName("ddt_id")] Guid? DdtId = null);
