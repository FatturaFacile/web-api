// <copyright file="CloseContractObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Handles <see cref="CloseContractObligationCommand"/> (Laravel "ContractObligationService::close"): only an open item can be closed.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseContractObligationCommandHandler(
    ContractRegisterBook book,
    IRepository<ContractObligation> obligations,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseContractObligationCommand, ContractObligationDto>
{
    /// <inheritdoc/>
    public Task<ContractObligationDto> Handle(CloseContractObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractObligationDto> HandleCoreAsync(CloseContractObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await book.RequireObligationAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!obligation.IsOpen)
        {
            throw ContractRegisterErrors.ObligationAlready(obligation.Status);
        }

        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        obligation.Close(command.Outcome, now, currentUser.UserId, command.Note);
        obligations.Update(obligation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentObligation(obligation, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
