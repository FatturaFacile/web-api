// <copyright file="GetWithholdingStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the withholding tax statement of a period (the canton narrows it down).</summary>
/// <param name="Year">The year.</param>
/// <param name="PeriodType">The type of the period: monthly, quarterly or annual.</param>
/// <param name="Period">The number of the period inside the year.</param>
/// <param name="Canton">The canton.</param>
public sealed record GetWithholdingStatementQuery(int? Year, string? PeriodType, int? Period, string? Canton) : IQuery<WithholdingStatementDto>;
