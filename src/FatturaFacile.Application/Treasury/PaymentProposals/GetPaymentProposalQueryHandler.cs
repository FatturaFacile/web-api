// <copyright file="GetPaymentProposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Handles <see cref="GetPaymentProposalQuery"/>.
/// </summary>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
public sealed class GetPaymentProposalQueryHandler(IRepository<PaymentProposal> proposals, IRepository<PaymentProposalLine> proposalLines)
    : IRequestHandler<GetPaymentProposalQuery, PaymentProposalDto>
{
    /// <inheritdoc/>
    public Task<PaymentProposalDto> Handle(GetPaymentProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentProposalDto> HandleCoreAsync(GetPaymentProposalQuery query, CancellationToken cancellationToken)
    {
        var proposal = await proposals.GetByIdAsync(query.PaymentProposalId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentProposalNotFound();
        var proposalId = proposal.Id;
        var lines = await proposalLines.ListAsync(l => l.PaymentProposalId == proposalId, cancellationToken).ConfigureAwait(false);
        return PaymentProposalPresenter.Present(proposal, lines);
    }
}
