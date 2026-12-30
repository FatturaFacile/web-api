// <copyright file="UpdateGovObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovObligationCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The obligation rules.</param>
/// <param name="directory">The members.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovObligationCommandHandler(GovernanceAccess access, GovernanceObligations rules, GovernanceDirectory directory, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovObligationCommand, GovObligationDto>
{
    /// <inheritdoc/>
    public Task<GovObligationDto> Handle(UpdateGovObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(GovObligation obligation, GovObligationInput input)
    {
        obligation.Framework = input.FrameworkSent ? input.Framework! : obligation.Framework;
        obligation.Jurisdiction = input.JurisdictionSent ? input.Jurisdiction! : obligation.Jurisdiction;
        obligation.Title = input.TitleSent ? input.Title! : obligation.Title;
        obligation.Description = input.DescriptionSent ? input.Description : obligation.Description;
        obligation.LegalReference = input.LegalReferenceSent ? input.LegalReference : obligation.LegalReference;
        obligation.Recurrence = input.RecurrenceSent ? input.Recurrence! : obligation.Recurrence;
        obligation.DueDate = input.DueDate ?? obligation.DueDate;
        obligation.ReminderDays = input.ReminderDays ?? obligation.ReminderDays;
        obligation.OwnerId = input.OwnerIdSent ? input.OwnerId : obligation.OwnerId;
        obligation.EvidenceDocumentId = input.EvidenceDocumentIdSent ? input.EvidenceDocumentId : obligation.EvidenceDocumentId;
        obligation.Notes = input.NotesSent ? input.Notes : obligation.Notes;
    }

    private async Task<GovObligationDto> HandleCoreAsync(UpdateGovObligationCommand request, CancellationToken cancellationToken)
    {
        var obligation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!GovObligationStatuses.Open.Contains(obligation.Status, StringComparer.Ordinal))
        {
            throw GovernanceErrors.ObligationLocked(obligation.Status);
        }

        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        await rules.EnsureEvidenceAsync(input.EvidenceDocumentId, cancellationToken).ConfigureAwait(false);
        Apply(obligation, input);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(obligation, cancellationToken).ConfigureAwait(false);
    }
}
