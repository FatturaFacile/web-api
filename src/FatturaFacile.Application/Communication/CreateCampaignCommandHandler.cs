// <copyright file="CreateCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="CreateCampaignCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="rules">The campaign rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCampaignCommandHandler(IRepository<CommunicationCampaign> campaigns, CommunicationCampaigns rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCampaignCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(CampaignInput input, CancellationToken cancellationToken)
    {
        CommunicationCampaign campaign = new();
        await rules.ApplyAsync(campaign, input, cancellationToken).ConfigureAwait(false);
        await campaigns.AddAsync(campaign, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(campaign);
    }
}
