// <copyright file="CreateRegisterContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="CreateRegisterContractCommand"/>.
/// </summary>
/// <param name="contracts">The supplier contracts.</param>
/// <param name="tenants">The active company.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRegisterContractCommandHandler(
    IRepository<SupplierContract> contracts,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRegisterContractCommand, RegisterContractDto>
{
    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(CreateRegisterContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(CreateRegisterContractCommand command, CancellationToken cancellationToken)
    {
        if (!string.Equals(command.Kind.Value, ContractKinds.Supplier, StringComparison.Ordinal))
        {
            throw ContractRegisterErrors.CustomerPending();
        }

        var contract = new SupplierContract(
            command.CounterpartyId.Value!.Value,
            command.ContractNumber.Value!,
            command.Title.Value!,
            SupplierContractTypes.Framework,
            command.StartDate.Value!.Value,
            command.EndDate.Value!.Value);
        contract.AssignTenant(tenants.TenantId);
        contract.SetAmounts(command.ContractValue.Value ?? 0m, 0m, minimumSpendAmount: null);
        contract.ChangeStatus(command.Status.Value ?? SupplierContractStatuses.Active);
        contract.SetRenewalTerms(
            command.AutoRenew.Value ?? false,
            command.NoticePeriodDays.Value,
            command.RenewalTermMonths.Value,
            command.AlertDaysBefore.Value ?? SupplierContract.DefaultAlertDaysBefore);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
