// <copyright file="ListScoresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Lists the scores, the latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="CustomerId">The customer to keep.</param>
public sealed record ListScoresQuery(GridRequest Grid, string? CustomerId) : IQuery<GridResult<ScoreDto>>;
