// <copyright file="EbillWebhookOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// What was done with one notification.
/// </summary>
/// <param name="EventId">The identifier of the notification.</param>
/// <param name="Outcome">"applied", "duplicate", "duplicate_state" or "ignored_out_of_order".</param>
public sealed record EbillWebhookOutcomeDto(string EventId, string Outcome);
