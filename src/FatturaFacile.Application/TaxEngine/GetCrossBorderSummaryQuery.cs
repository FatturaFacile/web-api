// <copyright file="GetCrossBorderSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets the cross-border revenue of a year, or a quarter of it, by destination country.</summary>
/// <param name="Year">The year; the current one when not set.</param>
/// <param name="Quarter">The quarter, when set.</param>
public sealed record GetCrossBorderSummaryQuery(int? Year, int? Quarter) : IRequest<CrossBorderSummaryDto>;
