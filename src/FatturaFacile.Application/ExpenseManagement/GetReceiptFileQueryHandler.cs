// <copyright file="GetReceiptFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="GetReceiptFileQuery"/>: the managers, whoever stored the receipt and the owners of the reports that use it may download it.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="store">The file store.</param>
public sealed class GetReceiptFileQueryHandler(
    IRepository<ExpenseReceipt> receipts,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    IExpenseReceiptStore store)
    : IRequestHandler<GetReceiptFileQuery, ExpenseReceiptFile>
{
    /// <inheritdoc/>
    public Task<ExpenseReceiptFile> Handle(GetReceiptFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReceiptFile> HandleCoreAsync(GetReceiptFileQuery request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var receipt = await receipts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReceiptNotFound();
        if (!viewer.IsManager && receipt.CreatedBy != viewer.UserId && !await UsedByOwnReportAsync(receipt.Id, viewer.UserId, cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.Forbidden();
        }

        var content = await store.ReadAsync(receipt.Path, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReceiptNotFound();
        return new ExpenseReceiptFile(receipt.OriginalName, receipt.MimeType, content);
    }

    private async Task<bool> UsedByOwnReportAsync(Guid receiptId, Guid userId, CancellationToken cancellationToken)
    {
        var reportIds = (await lines.ListAsync(l => l.ReceiptId == receiptId, cancellationToken).ConfigureAwait(false))
            .Select(l => l.ExpenseReportId)
            .Distinct()
            .ToList();
        return reportIds.Count > 0 && await reports.AnyAsync(r => reportIds.Contains(r.Id) && r.UserId == userId, cancellationToken).ConfigureAwait(false);
    }
}
