// <copyright file="DeleteExpenseReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="DeleteExpenseReportCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="reports">The report repository.</param>
/// <param name="items">The line repository.</param>
/// <param name="store">The receipts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteExpenseReportCommandHandler(
    ExpenseReportBook book,
    ExpenseReportAccess access,
    IRepository<PrjExpenseReport> reports,
    IRepository<PrjExpenseItem> items,
    IExpenseReceiptStore store,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteExpenseReportCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteExpenseReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        access.EnsureOwner(report);
        if (!string.Equals(report.Status, PrjExpenseVocabulary.Draft, StringComparison.Ordinal))
        {
            throw ExpenseErrors.DeleteOnlyDraft(report.Status);
        }

        var lines = await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        lines.ToList().ForEach(items.Remove);
        reports.Remove(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var line in lines.Where(i => i.ReceiptPath is not null))
        {
            await store.DeleteAsync(line.ReceiptPath!).ConfigureAwait(false);
        }

        return Unit.Value;
    }
}
