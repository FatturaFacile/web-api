// <copyright file="ListWebhookDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The delivery log, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EndpointId">The endpoint.</param>
/// <param name="Status">The status.</param>
/// <param name="EventName">The event.</param>
public sealed record ListWebhookDeliveriesQuery(GridRequest Grid, string? EndpointId, string? Status, string? EventName)
    : IRequest<GridResult<WebhookDeliveryDto>>;
