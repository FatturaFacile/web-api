// <copyright file="GetClmObligationComplianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Gets the obligation compliance dashboard: the counters and a filterable list ordered by due day.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record GetClmObligationComplianceQuery(GridRequest Grid, ClmObligationFilter Filter) : IQuery<ClmObligationComplianceResult>;
