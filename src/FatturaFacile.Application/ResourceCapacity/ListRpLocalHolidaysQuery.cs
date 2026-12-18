// <copyright file="ListRpLocalHolidaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the recorded local holidays, generic ones included.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRpLocalHolidaysQuery(GridRequest Grid) : IQuery<GridResult<RpLocalHolidayDto>>;
