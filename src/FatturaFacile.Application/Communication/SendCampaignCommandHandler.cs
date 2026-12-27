// <copyright file="SendCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SendCampaignCommand"/>.</summary>
/// <param name="runner">The runner.</param>
public sealed class SendCampaignCommandHandler(CampaignRunner runner) : IRequestHandler<SendCampaignCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(SendCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runner.RunAsync(request.Id, cancellationToken);
    }
}
