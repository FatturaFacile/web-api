// <copyright file="CreateContractCallOffCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Places a call-off order on a framework agreement (Laravel "FrameworkAgreementService::callOff"): the rules of the
/// agreement are checked, the purchase order module writes the draft order, then the released quantities and the consumed
/// amount of the agreement grow. All in the request transaction, so a refused order leaves the agreement untouched.
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="lines">The agreement lines.</param>
/// <param name="writer">The writer of the call-off purchase order.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractCallOffCommandHandler(SupplierContractAccess access, IRepository<SupplierContractLine> lines, ICallOffOrderWriter writer, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateContractCallOffCommand, CallOffOrderDto>
{
    /// <inheritdoc />
    public Task<CallOffOrderDto> Handle(CreateContractCallOffCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CallOffOrderDto> HandleCoreAsync(CreateContractCallOffCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireAsync(request.ContractId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.SupplierContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(l => l.Id);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var draft = ContractCallOffPlanner.Plan(contract, byId, request.Input, today);
        var order = await writer.CreateAsync(draft, cancellationToken).ConfigureAwait(false);
        foreach (var line in draft.Lines)
        {
            var contractLine = byId[line.SupplierContractLineId];
            contractLine.Release(line.Quantity);

            // The lines come from an untracked list: mark them changed so that the release is saved.
            lines.Update(contractLine);
        }

        contract.Consume(draft.NetAmount);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return order;
    }
}
