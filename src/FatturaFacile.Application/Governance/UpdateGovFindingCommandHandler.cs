// <copyright file="UpdateGovFindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovFindingCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The finding rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovFindingCommandHandler(GovernanceAccess access, GovernanceFindings rules, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovFindingCommand, GovFindingDto>
{
    /// <inheritdoc/>
    public Task<GovFindingDto> Handle(UpdateGovFindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovFindingDto> HandleCoreAsync(UpdateGovFindingCommand request, CancellationToken cancellationToken)
    {
        var finding = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!GovFindingStatuses.StillOpen.Contains(finding.Status, StringComparer.Ordinal))
        {
            throw GovernanceErrors.FindingLocked(finding.Status);
        }

        var input = request.Input;
        await rules.EnsureLinksAsync(input, cancellationToken).ConfigureAwait(false);
        finding.Title = input.Title ?? finding.Title;
        finding.Description = input.DescriptionSent ? input.Description : finding.Description;
        finding.Severity = input.Severity ?? finding.Severity;
        finding.Recommendation = input.RecommendationSent ? input.Recommendation : finding.Recommendation;
        finding.OwnerId = input.OwnerIdSent ? input.OwnerId : finding.OwnerId;
        finding.RiskId = input.RiskIdSent ? input.RiskId : finding.RiskId;
        finding.ControlId = input.ControlIdSent ? input.ControlId : finding.ControlId;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(finding, cancellationToken).ConfigureAwait(false);
    }
}
