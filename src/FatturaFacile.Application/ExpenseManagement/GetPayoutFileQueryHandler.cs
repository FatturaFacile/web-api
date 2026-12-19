// <copyright file="GetPayoutFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="GetPayoutFileQuery"/>.</summary>
/// <param name="payouts">The payouts.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="store">The file store.</param>
public sealed class GetPayoutFileQueryHandler(
    IRepository<ExpensePayout> payouts,
    ExpenseActors actors,
    ExpenseReportAccess access,
    IExpenseReceiptStore store)
    : IRequestHandler<GetPayoutFileQuery, ExpenseReceiptFile>
{
    /// <summary>The content type of the payout files.</summary>
    public const string ContentType = "application/json";

    /// <inheritdoc/>
    public Task<ExpenseReceiptFile> Handle(GetPayoutFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReceiptFile> HandleCoreAsync(GetPayoutFileQuery request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsFinance)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var payout = await payouts.GetByIdAsync(request.PayoutId, cancellationToken).ConfigureAwait(false);
        if (payout is null || payout.ExpenseReportId != report.Id || string.IsNullOrEmpty(payout.Path))
        {
            throw ExpenseErrors.PayoutFileNotFound();
        }

        var content = await store.ReadAsync(payout.Path, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.PayoutFileNotFound();
        return new ExpenseReceiptFile(payout.FileName ?? $"{report.ReportNumber}-{payout.Channel}.json", ContentType, content);
    }
}
