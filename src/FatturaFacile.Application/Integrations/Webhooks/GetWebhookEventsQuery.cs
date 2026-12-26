// <copyright file="GetWebhookEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The events that can be subscribed to.</summary>
public sealed record GetWebhookEventsQuery : IRequest<WebhookEventsDto>;
