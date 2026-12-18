// <copyright file="ListRpTargetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the utilization targets.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRpTargetsQuery(GridRequest Grid) : IQuery<GridResult<RpTargetDto>>;
