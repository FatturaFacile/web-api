// <copyright file="OaiWebhookReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The acknowledgement of a callback.</summary>
/// <param name="EventId">The stored callback.</param>
/// <param name="Event">The event name.</param>
/// <param name="Duplicate">Whether the same delivery was already stored.</param>
public sealed record OaiWebhookReceiptDto(Guid EventId, string Event, bool Duplicate);
