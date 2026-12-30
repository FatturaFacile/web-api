// <copyright file="GetWebhookDeliveryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>A delivery with its payload and attempts.</summary>
/// <param name="Id">The delivery.</param>
public sealed record GetWebhookDeliveryQuery(Guid Id) : IRequest<WebhookDeliveryDto>;
