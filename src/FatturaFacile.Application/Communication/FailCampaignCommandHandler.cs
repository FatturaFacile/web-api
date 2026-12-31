// <copyright file="FailCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="FailCampaignCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FailCampaignCommandHandler(CommunicationCampaigns rules, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<FailCampaignCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(FailCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(FailCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(campaign.Status, CampaignStatuses.Scheduled, StringComparison.Ordinal))
        {
            return false;
        }

        campaign.Status = CampaignStatuses.Failed;
        campaign.CompletedAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
