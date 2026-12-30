// <copyright file="ListApiKeysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations;

/// <summary>Lists the API keys of the tenant.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListApiKeysQuery(GridRequest Grid) : IRequest<GridResult<ApiKeyDto>>;
