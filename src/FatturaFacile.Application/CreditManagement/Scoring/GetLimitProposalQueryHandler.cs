// <copyright file="GetLimitProposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Handles <see cref="GetLimitProposalQuery"/>.</summary>
/// <param name="proposals">The proposal reader.</param>
/// <param name="source">The customer reader.</param>
public sealed class GetLimitProposalQueryHandler(LimitProposalReader proposals, CustomerScoringSource source)
    : IRequestHandler<GetLimitProposalQuery, LimitProposalDto>
{
    /// <inheritdoc/>
    public Task<LimitProposalDto> Handle(GetLimitProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitProposalDto> HandleCoreAsync(GetLimitProposalQuery request, CancellationToken cancellationToken)
    {
        await source.EnsureCustomerAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        return await proposals.ProposeAsync(request.CustomerId, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.ScoreMissing();
    }
}
