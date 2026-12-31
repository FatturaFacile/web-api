// <copyright file="ListOaiWebhookEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the callbacks of the company, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Status">The status.</param>
/// <param name="Event">The event name.</param>
public sealed record ListOaiWebhookEventsQuery(GridRequest Grid, string? Status, string? Event) : IRequest<GridResult<OaiWebhookEventDto>>;
