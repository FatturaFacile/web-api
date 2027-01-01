// <copyright file="SubmitRfqBidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="SubmitRfqBidCommand"/> (Laravel "SubmitExternalSupplierBidHandler").
/// </summary>
/// <param name="access">The portal access rule.</param>
/// <param name="submitter">Stores the bid.</param>
/// <param name="bids">The bids.</param>
/// <param name="bidAssembler">The bid presenter.</param>
public sealed class SubmitRfqBidCommandHandler(
    RfqPortalAccess access,
    RfqBidSubmitter submitter,
    IRepository<RfqBid> bids,
    RfqBidAssembler bidAssembler)
    : IRequestHandler<SubmitRfqBidCommand, RfqBidDto>
{
    /// <inheritdoc/>
    public Task<RfqBidDto> Handle(SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqBidDto> HandleCoreAsync(SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var bid = await submitter.SubmitAsync(session, request, cancellationToken).ConfigureAwait(false);
        var current = await bids.GetByIdAsync(bid.Id, cancellationToken).ConfigureAwait(false) ?? bid;
        return await bidAssembler.PresentAsync(current, cancellationToken).ConfigureAwait(false);
    }
}
