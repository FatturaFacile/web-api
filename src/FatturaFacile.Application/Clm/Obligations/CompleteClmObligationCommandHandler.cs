// <copyright file="CompleteClmObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Handles <see cref="CompleteClmObligationCommand"/>: a closed obligation cannot be completed again; when the obligation has a
/// recurrence rule, the next occurrence is created pending (unless the rule has ended).
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteClmObligationCommandHandler(
    IRepository<ClmContractObligation> obligations,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteClmObligationCommand, ClmObligationDto>
{
    /// <inheritdoc/>
    public Task<ClmObligationDto> Handle(CompleteClmObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmObligationDto> HandleCoreAsync(CompleteClmObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await obligations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.ObligationNotFound();
        if (obligation.IsClosed)
        {
            throw ClmErrors.ObligationAlreadyClosed();
        }

        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        obligation.Close(ClmObligationStatuses.Completed, now, currentUser.UserId, command.EvidenceDocumentId, command.CompletionNotes);
        obligations.Update(obligation);
        if (ClmRecurrenceRule.Parse(obligation.RecurrenceRule)?.NextDue(obligation.DueDate) is { } nextDue)
        {
            await obligations.AddAsync(obligation.SpawnNext(nextDue), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentObligation(obligation);
    }
}
