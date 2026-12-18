// <copyright file="UploadExpenseReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Attaches the receipt to a line of a report the employee may still change; a second upload replaces the first.</summary>
public sealed record UploadExpenseReceiptCommand : ICommand<ExpenseItemDto>
{
    /// <summary>Gets the report.</summary>
    public Guid ReportId { get; init; }

    /// <summary>Gets the line.</summary>
    public Guid ItemId { get; init; }

    /// <summary>Gets the file.</summary>
    public ReceiptUpload? File { get; init; }
}
