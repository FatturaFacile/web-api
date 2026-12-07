// <copyright file="GetUs1099SummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Summarizes the 1099 payments of a calendar year (Laravel "Us1099Controller@summary").
/// </summary>
/// <param name="Year">The calendar year (required, 2000 to 2100).</param>
public sealed record GetUs1099SummaryQuery(int? Year = null) : IQuery<Us1099SummaryDto>;
