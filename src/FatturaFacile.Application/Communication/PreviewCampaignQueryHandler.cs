// <copyright file="PreviewCampaignQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="PreviewCampaignQuery"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="audience">The audience rules.</param>
public sealed class PreviewCampaignQueryHandler(CommunicationCampaigns rules, CampaignAudience audience) : IRequestHandler<PreviewCampaignQuery, CampaignPreviewDto>
{
    /// <inheritdoc/>
    public Task<CampaignPreviewDto> Handle(PreviewCampaignQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CampaignPreviewDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var members = await audience.MembersAsync(campaign, cancellationToken).ConfigureAwait(false);
        var suppressed = members.Where(m => m.SuppressionReason is not null)
            .GroupBy(m => m.SuppressionReason!, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return new CampaignPreviewDto(members.Count, members.Count(m => m.SuppressionReason is null), suppressed);
    }
}
