// <copyright file="GetWebhookEndpointQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>One endpoint.</summary>
/// <param name="Id">The endpoint.</param>
public sealed record GetWebhookEndpointQuery(Guid Id) : IRequest<WebhookEndpointDto>;
