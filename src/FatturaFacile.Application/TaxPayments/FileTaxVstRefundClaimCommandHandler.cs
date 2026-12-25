// <copyright file="FileTaxVstRefundClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="FileTaxVstRefundClaimCommand"/>.</summary>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FileTaxVstRefundClaimCommandHandler(TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<FileTaxVstRefundClaimCommand, TaxVstRefundClaimDto>
{
    /// <inheritdoc/>
    public Task<TaxVstRefundClaimDto> Handle(FileTaxVstRefundClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstRefundClaimDto> HandleCoreAsync(FileTaxVstRefundClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await store.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(claim.Status, TaxVstStatuses.Draft, StringComparison.Ordinal))
        {
            throw TaxVstErrors.ClaimAlreadyFiled();
        }

        if (claim.ClaimDeadline < store.Today)
        {
            throw TaxVstErrors.ClaimExpired(claim.ClaimDeadline);
        }

        claim.Status = TaxVstStatuses.Filed;
        claim.FiledAt = store.Now;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(claim);
    }
}
