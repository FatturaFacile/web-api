// <copyright file="ListVatActivitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Lists the separate VAT activities, the main one first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="IsActive">Only active or inactive activities.</param>
public sealed record ListVatActivitiesQuery(GridRequest Grid, bool? IsActive) : IQuery<GridResult<VatActivityDto>>;
