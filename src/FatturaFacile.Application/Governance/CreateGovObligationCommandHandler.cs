// <copyright file="CreateGovObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovObligationCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The obligation rules.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovObligationCommandHandler(GovernanceAccess access, GovernanceObligations rules, IRepository<GovObligation> obligations, GovernanceDirectory directory, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovObligationCommand, GovObligationDto>
{
    /// <inheritdoc/>
    public Task<GovObligationDto> Handle(CreateGovObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovObligationDto> HandleCoreAsync(CreateGovObligationCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        await rules.EnsureEvidenceAsync(input.EvidenceDocumentId, cancellationToken).ConfigureAwait(false);
        var obligation = new GovObligation
        {
            Framework = input.Framework!,
            Jurisdiction = input.Jurisdiction!,
            Title = input.Title!,
            Description = input.Description,
            LegalReference = input.LegalReference,
            Recurrence = input.Recurrence!,
            DueDate = input.DueDate!.Value,
            ReminderDays = input.ReminderDays ?? GovObligation.DefaultReminderDays,
            OwnerId = input.OwnerId,
            EvidenceDocumentId = input.EvidenceDocumentId,
            Notes = input.Notes,
        };
        await obligations.AddAsync(obligation, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_OBLIGATION_CREATED",
            nameof(GovObligation),
            obligation.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["framework"] = obligation.Framework, ["due_date"] = obligation.DueDate },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(obligation, cancellationToken).ConfigureAwait(false);
    }
}
