// <copyright file="CancelCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="CancelCampaignCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelCampaignCommandHandler(CommunicationCampaigns rules, IUnitOfWork unitOfWork) : IRequestHandler<CancelCampaignCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(CancelCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (!CommunicationCampaigns.IsOpen(campaign))
        {
            throw CommunicationErrors.CampaignNotCancellable();
        }

        campaign.Status = CampaignStatuses.Cancelled;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(campaign);
    }
}
