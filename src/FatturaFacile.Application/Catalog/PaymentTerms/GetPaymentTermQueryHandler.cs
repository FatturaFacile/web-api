// <copyright file="GetPaymentTermQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Handles <see cref="GetPaymentTermQuery"/>.
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="installments">The installment repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPaymentTermQueryHandler(IRepository<PaymentTerm> terms, IRepository<PaymentTermInstallment> installments, IMapper mapper)
    : IRequestHandler<GetPaymentTermQuery, PaymentTermDto>
{
    /// <inheritdoc/>
    public Task<PaymentTermDto> Handle(GetPaymentTermQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PaymentTermDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentTerm), id);
        var children = await installments.ListAsync(i => i.PaymentTermId == id, cancellationToken).ConfigureAwait(false);
        return PaymentTermProjection.Assemble(mapper, term, children);
    }
}
