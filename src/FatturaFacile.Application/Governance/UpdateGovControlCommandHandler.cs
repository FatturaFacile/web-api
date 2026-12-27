// <copyright file="UpdateGovControlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovControlCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The control rules.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovControlCommandHandler(GovernanceAccess access, GovernanceControls rules, GovernanceDirectory directory, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovControlCommand, GovControlDto>
{
    /// <inheritdoc/>
    public Task<GovControlDto> Handle(UpdateGovControlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovControlDto> HandleCoreAsync(UpdateGovControlCommand request, CancellationToken cancellationToken)
    {
        var control = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (input.OwnerIdSent)
        {
            await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        }

        control.Title = input.TitleSent ? input.Title! : control.Title;
        control.Description = input.DescriptionSent ? input.Description : control.Description;
        control.ControlType = input.ControlTypeSent ? input.ControlType! : control.ControlType;
        control.FrameworkReference = input.FrameworkReferenceSent ? input.FrameworkReference : control.FrameworkReference;
        control.OwnerId = input.OwnerIdSent ? input.OwnerId : control.OwnerId;
        if (input.FrequencySent)
        {
            control.Frequency = input.Frequency!;
            if (string.Equals(control.Status, GovControlStatuses.Active, StringComparison.Ordinal))
            {
                control.NextTestDueDate = rules.NextTestDate(control, control.LastTestedAt);
            }
        }

        if (input.Status is { } status && !string.Equals(status, control.Status, StringComparison.Ordinal))
        {
            await rules.ChangeStatusAsync(control, status, cancellationToken).ConfigureAwait(false);
        }

        await ledger.RecordAsync("GOV_CONTROL_UPDATED", GovernanceControls.ResourceType, control.Id, details: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(control, withRisks: false, cancellationToken).ConfigureAwait(false);
    }
}
