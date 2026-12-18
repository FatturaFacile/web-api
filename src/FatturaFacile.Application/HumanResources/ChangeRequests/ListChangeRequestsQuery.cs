// <copyright file="ListChangeRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Lists the change requests, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListChangeRequestsQuery(GridRequest Grid) : IRequest<GridResult<ProfileChangeRequestDto>>;
