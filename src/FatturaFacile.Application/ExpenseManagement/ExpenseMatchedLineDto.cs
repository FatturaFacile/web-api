// <copyright file="ExpenseMatchedLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense line matched to a card statement line.</summary>
/// <param name="Id">The expense line.</param>
/// <param name="ExpenseReportId">The report of the line.</param>
/// <param name="ReportNumber">The number of the report.</param>
/// <param name="Amount">The amount of the line.</param>
public sealed record ExpenseMatchedLineDto(Guid Id, Guid ExpenseReportId, string? ReportNumber, decimal Amount);
