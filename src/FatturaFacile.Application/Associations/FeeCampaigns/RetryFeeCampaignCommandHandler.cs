// <copyright file="RetryFeeCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="RetryFeeCampaignCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="runner">The runner.</param>
public sealed class RetryFeeCampaignCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    FeeCampaignRunner runner)
    : IRequestHandler<RetryFeeCampaignCommand, FeeCampaignDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignDto> Handle(RetryFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignDto> HandleCoreAsync(RetryFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var campaign = await FeeCampaignLookup.RequireAsync(campaigns, request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(campaign.Status, AssociationFeeCampaign.DraftStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_finance.fee_campaign_not_started", "The campaign has not been started.");
        }

        await runner.RunAsync(campaign, cancellationToken).ConfigureAwait(false);
        return FeeCampaignDto.From(campaign);
    }
}
