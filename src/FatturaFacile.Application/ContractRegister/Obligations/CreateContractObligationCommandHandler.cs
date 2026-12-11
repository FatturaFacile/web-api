// <copyright file="CreateContractObligationCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="CreateContractObligationCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="tenants">The active company.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractObligationCommandHandler(
    ContractRegisterBook book,
    IRepository<ContractObligation> obligations,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractObligationCommand, ContractObligationDto>
{
    /// <inheritdoc/>
    public Task<ContractObligationDto> Handle(CreateContractObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractObligationDto> HandleCoreAsync(CreateContractObligationCommand command, CancellationToken cancellationToken)
    {
        await book.RequireOpenContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        await book.RequireMemberAsync(command.OwnerUserId.Value, cancellationToken).ConfigureAwait(false);
        var obligation = new ContractObligation(command.Kind, command.ContractId, command.Type.Value!, command.Title.Value!, command.DueDate.Value!.Value);
        obligation.AssignTenant(tenants.TenantId);
        obligation.Describe(new ContractObligationDetails(command.Description.Value, command.ResponsibleParty.Value, command.OwnerUserId.Value, command.Amount.Value, command.Currency.Value, command.RemindDaysBefore.Value));
        await obligations.AddAsync(obligation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentObligation(obligation, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
