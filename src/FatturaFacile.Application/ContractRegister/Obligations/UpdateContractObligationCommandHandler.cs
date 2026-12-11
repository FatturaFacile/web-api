// <copyright file="UpdateContractObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Handles <see cref="UpdateContractObligationCommand"/>: only an open item can change; a field that is not sent keeps its value.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateContractObligationCommandHandler(
    ContractRegisterBook book,
    IRepository<ContractObligation> obligations,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateContractObligationCommand, ContractObligationDto>
{
    /// <inheritdoc/>
    public Task<ContractObligationDto> Handle(UpdateContractObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractObligationDto> HandleCoreAsync(UpdateContractObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await book.RequireObligationAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!obligation.IsOpen)
        {
            throw ContractRegisterErrors.ObligationLocked(obligation.Status);
        }

        await book.RequireMemberAsync(command.OwnerUserId.Value, cancellationToken).ConfigureAwait(false);
        obligation.Revise(
            command.Type.Value!,
            command.Title.Value!,
            command.DueDate.Value!.Value,
            new ContractObligationDetails(
                command.Description.HasValue ? command.Description.Value : obligation.Description,
                command.ResponsibleParty.Value,
                command.OwnerUserId.HasValue ? command.OwnerUserId.Value : obligation.OwnerUserId,
                command.Amount.HasValue ? command.Amount.Value : obligation.Amount,
                command.Currency.HasValue ? command.Currency.Value : obligation.Currency,
                command.RemindDaysBefore.Value));
        obligations.Update(obligation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentObligation(obligation, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
