// <copyright file="ListDueWebhookDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The deliveries of the tenant that are due, for the worker.</summary>
public sealed record ListDueWebhookDeliveriesQuery : IRequest<IReadOnlyList<Guid>>;
