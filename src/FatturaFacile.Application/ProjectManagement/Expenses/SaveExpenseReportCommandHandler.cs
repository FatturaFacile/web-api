// <copyright file="SaveExpenseReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="SaveExpenseReportCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="lines">The lines.</param>
/// <param name="reports">The report repository.</param>
/// <param name="items">The line repository.</param>
/// <param name="store">The receipts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveExpenseReportCommandHandler(
    ExpenseReportBook book,
    ExpenseReportAccess access,
    ExpenseLines lines,
    IRepository<PrjExpenseReport> reports,
    IRepository<PrjExpenseItem> items,
    IExpenseReceiptStore store,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveExpenseReportCommand, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(SaveExpenseReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(SaveExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var creating = request.Id is null;
        var report = creating ? new PrjExpenseReport { EmployeeUserId = access.Me() } : await book.RequireAsync(request.Id!.Value, cancellationToken).ConfigureAwait(false);
        if (!creating)
        {
            access.EnsureCanChange(report);
        }

        report.Title = request.Title.Value!;
        report.PeriodStart = request.PeriodStart.Value!.Value;
        report.PeriodEnd = request.PeriodEnd.Value!.Value;
        report.Currency = request.Currency.Value!;

        var current = creating ? [] : await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var resolved = await lines.ResolveAsync(report, request.Items, current, cancellationToken).ConfigureAwait(false);
        ExpenseRules.Recalculate(report, resolved.Select(r => r.Item));

        if (creating)
        {
            await reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        }

        foreach (var (item, isNew) in resolved)
        {
            if (isNew)
            {
                await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                items.Update(item);
            }
        }

        var kept = resolved.Select(r => r.Item.Id).ToHashSet();
        var removed = current.Where(i => !kept.Contains(i.Id)).ToList();
        removed.ForEach(items.Remove);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var gone in removed.Where(i => i.ReceiptPath is not null))
        {
            await store.DeleteAsync(gone.ReceiptPath!).ConfigureAwait(false);
        }

        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
