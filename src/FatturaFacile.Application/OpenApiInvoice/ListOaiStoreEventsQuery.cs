// <copyright file="ListOaiStoreEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the journal of store actions, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="StoreId">The store.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
/// <param name="Action">The action.</param>
public sealed record ListOaiStoreEventsQuery(GridRequest Grid, string? StoreId, string? FiscalId, string? Action) : IRequest<GridResult<OaiStoreEventDto>>;
