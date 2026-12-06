// <copyright file="ListSupplierTermsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the agreements by supplier, the most recent first (Laravel "SupplierTermService::list").
/// </summary>
/// <param name="terms">The agreements.</param>
public sealed class ListSupplierTermsQueryHandler(IRepository<PayableSupplierTerm> terms)
    : IRequestHandler<ListSupplierTermsQuery, IReadOnlyList<SupplierTermDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SupplierTermDto>> Handle(ListSupplierTermsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierTermDto>> HandleCoreAsync(ListSupplierTermsQuery request, CancellationToken cancellationToken)
    {
        var text = PayableInputs.Text(request.SupplierId);
        var supplier = PayableInputs.Id(text);
        if (text is not null && supplier is null)
        {
            return [];
        }

        var rows = supplier is { } id
            ? await terms.ListAsync(t => t.SupplierId == id, cancellationToken).ConfigureAwait(false)
            : await terms.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.SupplierId).ThenByDescending(t => t.ValidFrom).Select(SupplierTermPresenter.Map)];
    }
}
