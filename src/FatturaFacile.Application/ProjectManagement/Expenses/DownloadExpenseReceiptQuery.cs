// <copyright file="DownloadExpenseReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Reads the receipt of a line.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="ItemId">The line.</param>
public sealed record DownloadExpenseReceiptQuery(Guid ReportId, Guid ItemId) : IQuery<ExpenseReceiptFile>;
