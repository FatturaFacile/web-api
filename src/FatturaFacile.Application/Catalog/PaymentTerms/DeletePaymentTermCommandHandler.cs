// <copyright file="DeletePaymentTermCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Handles <see cref="DeletePaymentTermCommand"/>: the installments follow their term (the foreign key cascades).
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="installments">The installment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePaymentTermCommandHandler(IRepository<PaymentTerm> terms, IRepository<PaymentTermInstallment> installments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePaymentTermCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePaymentTermCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentTerm), id);
        foreach (var installment in await installments.ListAsync(i => i.PaymentTermId == id, cancellationToken).ConfigureAwait(false))
        {
            installments.Remove(installment);
        }

        terms.Remove(term);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
