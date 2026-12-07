// <copyright file="ListUs1099PaymentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="ListUs1099PaymentsQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="payments">The payment repository.</param>
public sealed class ListUs1099PaymentsQueryHandler(LedgerAccountingAccess access, IRepository<Us1099Payment> payments)
    : IRequestHandler<ListUs1099PaymentsQuery, IReadOnlyList<Us1099PaymentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Us1099PaymentDto>> Handle(ListUs1099PaymentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<Us1099PaymentDto>> HandleCoreAsync(ListUs1099PaymentsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var recipient = request.RecipientId;
        var rows = request.Year is { } year
            ? await ListOfYearAsync(year, recipient, cancellationToken).ConfigureAwait(false)
            : await payments.ListAsync(p => recipient == null || p.RecipientId == recipient, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.PaidOn).ThenBy(p => p.Id).Select(Us1099PaymentDto.From)];
    }

    private Task<IReadOnlyList<Us1099Payment>> ListOfYearAsync(int year, Guid? recipient, CancellationToken cancellationToken)
    {
        var (first, last) = Us1099Years.Bounds(year);
        return payments.ListAsync(p => p.PaidOn >= first && p.PaidOn <= last && (recipient == null || p.RecipientId == recipient), cancellationToken);
    }
}
