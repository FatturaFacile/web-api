// <copyright file="WaiveClmObligationCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="WaiveClmObligationCommand"/>: a closed obligation cannot be waived.
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WaiveClmObligationCommandHandler(
    IRepository<ClmContractObligation> obligations,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<WaiveClmObligationCommand, ClmObligationDto>
{
    /// <inheritdoc/>
    public Task<ClmObligationDto> Handle(WaiveClmObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmObligationDto> HandleCoreAsync(WaiveClmObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await obligations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.ObligationNotFound();
        if (obligation.IsClosed)
        {
            throw ClmErrors.ObligationAlreadyClosed();
        }

        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        obligation.Close(ClmObligationStatuses.Waived, now, currentUser.UserId, evidenceId: null, command.CompletionNotes);
        obligations.Update(obligation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentObligation(obligation);
    }
}
