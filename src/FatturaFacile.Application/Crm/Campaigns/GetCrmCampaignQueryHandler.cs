// <copyright file="GetCrmCampaignQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="GetCrmCampaignQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
public sealed class GetCrmCampaignQueryHandler(IRepository<CrmCampaign> campaigns) : IRequestHandler<GetCrmCampaignQuery, CrmCampaignDto>
{
    /// <inheritdoc/>
    public Task<CrmCampaignDto> Handle(GetCrmCampaignQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCampaignDto> HandleCoreAsync(GetCrmCampaignQuery request, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmCampaign), request.Id);
        return CrmCampaignDto.From(campaign);
    }
}
