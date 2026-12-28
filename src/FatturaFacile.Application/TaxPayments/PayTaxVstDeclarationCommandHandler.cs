// <copyright file="PayTaxVstDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="PayTaxVstDeclarationCommand"/>.</summary>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayTaxVstDeclarationCommandHandler(TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<PayTaxVstDeclarationCommand, TaxVstDeclarationDto>
{
    /// <inheritdoc/>
    public Task<TaxVstDeclarationDto> Handle(PayTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstDeclarationDto> HandleCoreAsync(PayTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireDeclarationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(declaration.Status, TaxVstStatuses.Paid, StringComparison.Ordinal))
        {
            throw TaxVstErrors.AlreadyPaid();
        }

        if (!string.Equals(declaration.Status, TaxVstStatuses.Declared, StringComparison.Ordinal))
        {
            throw TaxVstErrors.NotDeclared();
        }

        var amount = TaxVstCalculator.Cents(request.Amount!.Value);
        if (amount < declaration.TaxAmount)
        {
            throw TaxVstErrors.PaymentInsufficient(declaration.TaxAmount);
        }

        declaration.Status = TaxVstStatuses.Paid;
        declaration.PaidOn = request.PaidOn;
        declaration.PaidAmount = amount;
        declaration.PaymentReference = request.PaymentReference;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration);
    }
}
