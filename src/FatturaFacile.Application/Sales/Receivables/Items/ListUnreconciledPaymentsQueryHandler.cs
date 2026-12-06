// <copyright file="ListUnreconciledPaymentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the unreconciled payments of a customer.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="reconciler">The reconciler.</param>
public sealed class ListUnreconciledPaymentsQueryHandler(
    IRepository<Contact> contacts,
    ReceivableReconciler reconciler)
    : IRequestHandler<ListUnreconciledPaymentsQuery, IReadOnlyList<UnreconciledPaymentDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<UnreconciledPaymentDto>> Handle(ListUnreconciledPaymentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UnreconciledPaymentDto>> HandleCoreAsync(ListUnreconciledPaymentsQuery request, CancellationToken cancellationToken)
    {

        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        return await reconciler.UnreconciledPaymentsAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
    }
}
