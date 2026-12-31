// <copyright file="UpdateCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="UpdateCampaignCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCampaignCommandHandler(CommunicationCampaigns rules, IUnitOfWork unitOfWork) : IRequestHandler<UpdateCampaignCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(UpdateCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await rules.ApplyAsync(campaign, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(campaign);
    }
}
