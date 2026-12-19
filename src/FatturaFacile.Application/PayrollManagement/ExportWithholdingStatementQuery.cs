// <copyright file="ExportWithholdingStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the withholding tax statement of a canton for a period as a CSV file.</summary>
/// <param name="Year">The year.</param>
/// <param name="PeriodType">The type of period: monthly, quarterly or annual.</param>
/// <param name="Period">The number of the month or quarter, 1 for a year.</param>
/// <param name="Canton">The canton of work.</param>
public sealed record ExportWithholdingStatementQuery(int? Year, string? PeriodType, int? Period, string? Canton) : IQuery<PayrollDownloadFile>;
