// <copyright file="TransitionRegisterContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="TransitionRegisterContractCommand"/>: a contract held by an approval workflow is not moved from here, and a
/// contract cannot be activated after its end date.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="access">Who can terminate.</param>
/// <param name="changes">The status history.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The active company.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionRegisterContractCommandHandler(
    ContractRegisterBook book,
    ContractTerminationAccess access,
    IRepository<ContractStatusChange> changes,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<TransitionRegisterContractCommand, RegisterContractDto>
{
    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(TransitionRegisterContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(TransitionRegisterContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var target = command.Status.Value!;
        if (string.Equals(target, ContractLifecycleStatuses.Terminated, StringComparison.Ordinal))
        {
            await access.RequireAsync(command.Kind, cancellationToken).ConfigureAwait(false);
        }

        if (contract.IsLocked)
        {
            throw ContractRegisterErrors.LockedByWorkflow();
        }

        var from = ContractLifecycleStatuses.FromStored(contract.Status) ?? throw ContractRegisterErrors.StatusOutside(contract.Status);
        if (!ContractLifecycleStatuses.Next(from).Contains(target, StringComparer.Ordinal))
        {
            throw ContractRegisterErrors.TransitionInvalid(from, target);
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(target, ContractLifecycleStatuses.Active, StringComparison.Ordinal) && contract.EndsAt < today)
        {
            throw ContractRegisterErrors.EndDatePassed();
        }

        contract.ChangeStatus(target);
        var change = new ContractStatusChange(command.Kind, contract.Id, from, target, command.Reason.Value, currentUser.UserId);
        change.AssignTenant(tenants.TenantId);
        await changes.AddAsync(change, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, today);
    }
}
