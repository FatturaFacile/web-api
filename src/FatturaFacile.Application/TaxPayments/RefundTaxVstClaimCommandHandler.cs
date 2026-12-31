// <copyright file="RefundTaxVstClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="RefundTaxVstClaimCommand"/>.</summary>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefundTaxVstClaimCommandHandler(TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<RefundTaxVstClaimCommand, TaxVstRefundClaimDto>
{
    /// <inheritdoc/>
    public Task<TaxVstRefundClaimDto> Handle(RefundTaxVstClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstRefundClaimDto> HandleCoreAsync(RefundTaxVstClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await store.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(claim.Status, TaxVstStatuses.Refunded, StringComparison.Ordinal))
        {
            throw TaxVstErrors.ClaimAlreadyRefunded();
        }

        if (!string.Equals(claim.Status, TaxVstStatuses.Filed, StringComparison.Ordinal))
        {
            throw TaxVstErrors.ClaimNotFiled();
        }

        claim.Status = TaxVstStatuses.Refunded;
        claim.RefundedOn = request.PaidOn;
        claim.RefundedAmount = TaxVstCalculator.Cents(request.Amount!.Value);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(claim);
    }
}
