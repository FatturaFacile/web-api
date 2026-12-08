// <copyright file="ProcessEbillWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Webhooks;

/// <summary>
/// Authenticates, deduplicates and applies the notifications of a gateway.
/// </summary>
/// <param name="Slug">The unguessable slug of the address.</param>
/// <param name="Call">The call.</param>
public sealed record ProcessEbillWebhookCommand(string Slug, EbillWebhookCall Call) : IRequest<EbillWebhookResultDto>;
