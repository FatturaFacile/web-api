// <copyright file="DownloadExpenseReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="DownloadExpenseReceiptQuery"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="store">The receipts.</param>
public sealed class DownloadExpenseReceiptQueryHandler(ExpenseReportBook book, ExpenseReportAccess access, IExpenseReceiptStore store)
    : IRequestHandler<DownloadExpenseReceiptQuery, ExpenseReceiptFile>
{
    /// <inheritdoc/>
    public Task<ExpenseReceiptFile> Handle(DownloadExpenseReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReceiptFile> HandleCoreAsync(DownloadExpenseReceiptQuery request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.ReportId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanViewAsync(report, cancellationToken).ConfigureAwait(false);
        var line = (await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault(i => i.Id == request.ItemId) ?? throw ExpenseErrors.ItemNotFound();
        if (line.ReceiptPath is not { } path)
        {
            throw ExpenseErrors.ReceiptNotFound();
        }

        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReceiptNotFound();
        var name = line.ReceiptOriginalName ?? Path.GetFileName(path);
        return new ExpenseReceiptFile(name, ReceiptRules.ContentTypeOfName(name), content);
    }
}
