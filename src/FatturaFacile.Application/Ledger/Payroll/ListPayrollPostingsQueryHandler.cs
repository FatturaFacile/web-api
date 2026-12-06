// <copyright file="ListPayrollPostingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Handles <see cref="ListPayrollPostingsQuery"/>: the accounting access is checked first (Laravel policy "manageSettings").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="postings">The posting repository.</param>
public sealed class ListPayrollPostingsQueryHandler(LedgerAccountingAccess access, IRepository<PayrollLedgerPosting> postings)
    : IRequestHandler<ListPayrollPostingsQuery, IReadOnlyList<PayrollLedgerPostingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollLedgerPostingDto>> Handle(ListPayrollPostingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollLedgerPostingDto>> HandleCoreAsync(ListPayrollPostingsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var status = request.Status;
        var rows = string.IsNullOrEmpty(status)
            ? await postings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)
            : await postings.ListAsync(p => p.Status == status, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.RunDate).Select(PayrollLedgerPostingDto.From)];
    }
}
