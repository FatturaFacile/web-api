// <copyright file="ListApprovalCardDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The approval cards sent, newest first.</summary>
/// <param name="Filter">The filters.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListApprovalCardDeliveriesQuery(ApprovalCardFilter Filter, GridRequest Grid) : IRequest<GridResult<ApprovalCardDeliveryDto>>;
