// <copyright file="ParseCampaignListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ParseCampaignListQuery"/>.</summary>
public sealed class ParseCampaignListQueryHandler : IRequestHandler<ParseCampaignListQuery, CampaignListDto>
{
    /// <inheritdoc/>
    public Task<CampaignListDto> Handle(ParseCampaignListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(CampaignListDto.From(CampaignListParser.Parse(request.Input.Text!, request.Input.EmailColumn)));
    }
}
