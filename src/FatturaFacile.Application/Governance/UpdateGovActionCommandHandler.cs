// <copyright file="UpdateGovActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovActionCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The action rules.</param>
/// <param name="findingRules">The finding rules.</param>
/// <param name="directory">The members.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovActionCommandHandler(GovernanceAccess access, GovernanceActions rules, GovernanceFindings findingRules, GovernanceDirectory directory, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovActionCommand, GovActionDto>
{
    /// <inheritdoc/>
    public Task<GovActionDto> Handle(UpdateGovActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovActionDto> HandleCoreAsync(UpdateGovActionCommand request, CancellationToken cancellationToken)
    {
        var action = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!GovActionStatuses.StillOpen.Contains(action.Status, StringComparer.Ordinal))
        {
            throw GovernanceErrors.ActionLocked(action.Status);
        }

        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        if (input.DueDate is { } dueDate && dueDate != action.DueDate)
        {
            var finding = await findingRules.RequireAsync(action.FindingId, cancellationToken).ConfigureAwait(false);
            rules.EnsureTerm(finding.Severity, dueDate);
            action.DueDate = dueDate;
        }

        action.Title = input.Title ?? action.Title;
        action.Description = input.DescriptionSent ? input.Description : action.Description;
        action.OwnerId = input.OwnerId ?? action.OwnerId;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
