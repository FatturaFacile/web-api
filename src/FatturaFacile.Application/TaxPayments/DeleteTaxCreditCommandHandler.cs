// <copyright file="DeleteTaxCreditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="DeleteTaxCreditCommand"/>.</summary>
/// <param name="reservations">The credits.</param>
/// <param name="credits">The credits, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTaxCreditCommandHandler(TaxCreditReservations reservations, IRepository<TaxCredit> credits, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaxCreditCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTaxCreditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTaxCreditCommand request, CancellationToken cancellationToken)
    {
        var credit = await reservations.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (credit.UsedAmount > 0)
        {
            throw TaxPaymentErrors.CreditInUse();
        }

        credits.Remove(credit);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
