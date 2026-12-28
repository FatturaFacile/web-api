// <copyright file="ListTagsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The tags of the company, by name, with how many records carry each.</summary>
/// <param name="Term">Part of the name.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListTagsQuery(string? Term, GridRequest Grid) : IRequest<GridResult<CollabTagDto>>;
