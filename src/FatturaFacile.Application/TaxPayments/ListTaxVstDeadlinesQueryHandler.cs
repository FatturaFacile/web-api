// <copyright file="ListTaxVstDeadlinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxVstDeadlinesQuery"/>.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="claims">The claims.</param>
/// <param name="store">The records.</param>
public sealed class ListTaxVstDeadlinesQueryHandler(IRepository<TaxVstDeclaration> declarations, IRepository<TaxVstRefundClaim> claims, TaxVstStore store)
    : IRequestHandler<ListTaxVstDeadlinesQuery, IReadOnlyList<TaxVstDeadlineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TaxVstDeadlineDto>> Handle(ListTaxVstDeadlinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TaxVstDeadlineDto Item(string kind, Guid id, DateOnly deadline, decimal amount, string status, DateOnly today)
    {
        var days = TaxVstCalculator.DaysRemaining(deadline, today);
        return new TaxVstDeadlineDto { Kind = kind, Id = id, Deadline = deadline, Amount = amount, Status = status, DaysRemaining = days, Overdue = days < 0 };
    }

    private async Task<IReadOnlyList<TaxVstDeadlineDto>> HandleCoreAsync(ListTaxVstDeadlinesQuery request, CancellationToken cancellationToken)
    {
        var unpaid = await declarations.ListAsync(d => d.Status != TaxVstStatuses.Paid, cancellationToken).ConfigureAwait(false);
        var unrefunded = await claims.ListAsync(c => c.Status != TaxVstStatuses.Refunded, cancellationToken).ConfigureAwait(false);
        var today = store.Today;
        var items = unpaid.Select(d => Item("declaration_payment", d.Id, d.PaymentDeadline, d.TaxAmount, d.Status, today))
            .Concat(unrefunded.Select(c => Item("refund_claim", c.Id, c.ClaimDeadline, c.RefundAmount, c.Status, today)));
        return [.. items.OrderBy(i => i.DaysRemaining).ThenBy(i => i.Id)];
    }
}
