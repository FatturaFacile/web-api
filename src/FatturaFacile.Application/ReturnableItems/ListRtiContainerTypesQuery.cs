// <copyright file="ListRtiContainerTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the container types.</summary>
/// <param name="Category">The category.</param>
/// <param name="TrackingMode">The tracking mode.</param>
/// <param name="IsActive">The is active.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiContainerTypesQuery(string? Category, string? TrackingMode, bool? IsActive, string? Search, int Page, int PerPage) : IQuery<GridPagedResult<RtiContainerTypeDto>>;
