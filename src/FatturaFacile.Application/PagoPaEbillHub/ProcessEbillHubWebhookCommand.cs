// <copyright file="ProcessEbillHubWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Webhooks;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Authenticates, deduplicates and applies the notifications a network sends to the public webhook of a biller.</summary>
/// <param name="Slug">The secret part of the address of the webhook.</param>
/// <param name="Call">The call.</param>
public sealed record ProcessEbillHubWebhookCommand(string Slug, EbillWebhookCall Call) : ICommand<EbillWebhookResultDto>;
