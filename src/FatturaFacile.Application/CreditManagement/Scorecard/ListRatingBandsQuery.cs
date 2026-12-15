// <copyright file="ListRatingBandsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Lists the rating bands, from the lowest score range to the highest.</summary>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListRatingBandsQuery(GridRequest Grid) : IQuery<GridResult<RatingBandDto>>;
