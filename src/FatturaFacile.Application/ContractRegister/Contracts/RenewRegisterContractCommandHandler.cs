// <copyright file="RenewRegisterContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="RenewRegisterContractCommand"/>: a contract in renewal or expired is in force again with the new end date.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="renewals">The renewals.</param>
/// <param name="changes">The status history.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The active company.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewRegisterContractCommandHandler(
    ContractRegisterBook book,
    IRepository<ContractRenewal> renewals,
    IRepository<ContractStatusChange> changes,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<RenewRegisterContractCommand, RegisterContractDto>
{
    private static readonly string[] NotRenewable = [ContractLifecycleStatuses.Draft, ContractLifecycleStatuses.Review, ContractLifecycleStatuses.Terminated];

    private static readonly string[] InForceAgain = [ContractLifecycleStatuses.Renewal, ContractLifecycleStatuses.Expired];

    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(RenewRegisterContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(RenewRegisterContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var status = ContractLifecycleStatuses.FromStored(contract.Status);
        if (status is not null && NotRenewable.Contains(status, StringComparer.Ordinal))
        {
            throw ContractRegisterErrors.RenewStatus(status);
        }

        var currentEnd = contract.EndsAt;
        if (command.NewEndDate.Value is null && contract.RenewalTermMonths is null or 0)
        {
            throw ContractRegisterErrors.RenewNoTerm();
        }

        var newEnd = command.NewEndDate.Value ?? currentEnd.AddMonths(contract.RenewalTermMonths!.Value);
        if (newEnd <= currentEnd)
        {
            throw ContractRegisterErrors.RenewEndAfter();
        }

        var user = currentUser.UserId;
        var renewal = new ContractRenewal(command.Kind, contract.Id, currentEnd, newEnd, ContractRenewal.ManualMode, user);
        renewal.AssignTenant(tenants.TenantId);
        await renewals.AddAsync(renewal, cancellationToken).ConfigureAwait(false);
        contract.ExtendTo(newEnd);
        if (status is not null && InForceAgain.Contains(status, StringComparer.Ordinal))
        {
            contract.ChangeStatus(ContractLifecycleStatuses.Active);
            var change = new ContractStatusChange(command.Kind, contract.Id, status, ContractLifecycleStatuses.Active, $"Renewed until {newEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}", user);
            change.AssignTenant(tenants.TenantId);
            await changes.AddAsync(change, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
