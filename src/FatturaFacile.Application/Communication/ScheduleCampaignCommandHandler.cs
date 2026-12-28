// <copyright file="ScheduleCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ScheduleCampaignCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScheduleCampaignCommandHandler(CommunicationCampaigns rules, IUnitOfWork unitOfWork) : IRequestHandler<ScheduleCampaignCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(ScheduleCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(ScheduleCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (campaign.SegmentId is null)
        {
            throw CommunicationErrors.SegmentRequired();
        }

        campaign.Status = CampaignStatuses.Scheduled;
        campaign.ScheduledAt = request.Input.ScheduledAt!.Value.UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(campaign);
    }
}
