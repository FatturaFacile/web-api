// <copyright file="ListResourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Lists the people by name.</summary>
/// <param name="Grid">The page.</param>
public sealed record ListResourcesQuery(GridRequest Grid) : IRequest<GridResult<PersonResourceDto>>;
