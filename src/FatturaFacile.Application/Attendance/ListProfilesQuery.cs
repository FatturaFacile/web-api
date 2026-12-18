// <copyright file="ListProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the labour regime profiles that were saved.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Jurisdiction">The labour law filter, CH or IT (also sent as the country regime).</param>
/// <param name="SecoRegime">The recording regime filter.</param>
public sealed record ListProfilesQuery(GridRequest Grid, string? Jurisdiction, string? SecoRegime) : IQuery<GridResult<AttProfileDto>>;
