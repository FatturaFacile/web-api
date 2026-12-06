// <copyright file="GetSupplierContractBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Gets the balance of a framework agreement (Laravel "FrameworkAgreementController::balance").
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="lines">The agreement lines.</param>
/// <param name="orders">The source of the call-off order lines.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetSupplierContractBalanceQueryHandler(SupplierContractAccess access, IRepository<SupplierContractLine> lines, IContractOrderSource orders, ITenantCalendar calendar)
    : IRequestHandler<GetSupplierContractBalanceQuery, ContractBalanceDto>
{
    /// <inheritdoc />
    public Task<ContractBalanceDto> Handle(GetSupplierContractBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractBalanceDto> HandleCoreAsync(GetSupplierContractBalanceQuery request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireAsync(request.ContractId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.SupplierContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var orderLines = await orders.ListAsync(contract.Id, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return ContractBalanceCalculator.Calculate(contract, rows, orderLines, today);
    }
}
