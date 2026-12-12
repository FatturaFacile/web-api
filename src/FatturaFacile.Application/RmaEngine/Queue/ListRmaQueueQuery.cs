// <copyright file="ListRmaQueueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Lists the queue of returns for warehouse operators and customer service ("GET /api/v1/rma-engine/rmas"), newest request first
/// (oldest first with "sort=aging").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListRmaQueueQuery(GridRequest Grid, RmaQueueFilter Filter) : IQuery<GridResult<RmaAuthorizationDto>>;
