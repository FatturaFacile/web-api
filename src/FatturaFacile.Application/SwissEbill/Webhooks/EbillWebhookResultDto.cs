// <copyright file="EbillWebhookResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// The answer to a webhook.
/// </summary>
/// <param name="Events">The outcome of every notification.</param>
public sealed record EbillWebhookResultDto(IReadOnlyList<EbillWebhookOutcomeDto> Events);
