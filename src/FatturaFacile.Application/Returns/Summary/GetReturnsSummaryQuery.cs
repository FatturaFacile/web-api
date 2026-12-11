// <copyright file="GetReturnsSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// Gets the returns dashboard ("GET /api/v1/returns/summary").
/// </summary>
/// <param name="From">The first day, "yyyy-MM-dd" (default a year ago).</param>
/// <param name="To">The last day, "yyyy-MM-dd" (default today; not before the first day).</param>
public sealed record GetReturnsSummaryQuery(string? From, string? To) : IQuery<ReturnsSummaryDto>;
