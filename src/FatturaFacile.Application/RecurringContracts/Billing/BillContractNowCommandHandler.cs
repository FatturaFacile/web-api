// <copyright file="BillContractNowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Handles <see cref="BillContractNowCommand"/>. Like the legacy API it bills a contract in any state.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="service">The billing service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BillContractNowCommandHandler(
    RecurringContractCatalogue catalogue,
    RecurringBillingService service,
    IUnitOfWork unitOfWork) : IRequestHandler<BillContractNowCommand, BillNowResultDto>
{
    /// <inheritdoc/>
    public Task<BillNowResultDto> Handle(BillContractNowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BillNowResultDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var invoice = await service.BillNowAsync(contract, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BillNowResultDto(invoice.Id, invoice.InvoiceNumber, ContractAmounts.Format4(invoice.TotalGross));
    }
}
