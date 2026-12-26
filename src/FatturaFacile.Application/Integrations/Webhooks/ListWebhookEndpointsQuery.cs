// <copyright file="ListWebhookEndpointsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The endpoints of the tenant.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWebhookEndpointsQuery(GridRequest Grid) : IRequest<GridResult<WebhookEndpointDto>>;
