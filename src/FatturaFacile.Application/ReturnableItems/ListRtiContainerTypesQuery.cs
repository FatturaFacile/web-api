// <copyright file="ListRtiContainerTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the container types.</summary>
public sealed record ListRtiContainerTypesQuery(string? Category, string? TrackingMode, bool? IsActive, string? Search, int Page, int PerPage) : IQuery<GridPagedResult<RtiContainerTypeDto>>;
