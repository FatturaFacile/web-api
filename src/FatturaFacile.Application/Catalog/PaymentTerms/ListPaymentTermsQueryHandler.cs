// <copyright file="ListPaymentTermsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Handles <see cref="ListPaymentTermsQuery"/>.
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="installments">The installment repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPaymentTermsQueryHandler(
    IRepository<PaymentTerm> terms,
    IRepository<PaymentTermInstallment> installments,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListPaymentTermsQuery, IReadOnlyList<PaymentTermDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PaymentTermDto>> Handle(ListPaymentTermsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PaymentTermDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(terms.Query().OrderBy(t => t.Name), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(t => t.Id).ToList();
        var children = await executor.ToListAsync(installments.Query().Where(i => ids.Contains(i.PaymentTermId)), cancellationToken).ConfigureAwait(false);
        var byTerm = children.ToLookup(i => i.PaymentTermId);
        return [.. rows.Select(term => PaymentTermProjection.Assemble(mapper, term, byTerm[term.Id]))];
    }
}
