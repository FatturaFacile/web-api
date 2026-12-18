// <copyright file="ListRateCardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Lists the rate cards, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ProjectId">The project filter.</param>
/// <param name="UserId">The person filter.</param>
public sealed record ListRateCardsQuery(GridRequest Grid, Guid? ProjectId, Guid? UserId) : IQuery<GridResult<RateCardDto>>;
