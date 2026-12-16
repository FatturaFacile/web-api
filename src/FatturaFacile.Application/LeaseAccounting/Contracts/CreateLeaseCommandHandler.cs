// <copyright file="CreateLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="CreateLeaseCommand"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="numbers">The document numbers.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateLeaseCommandHandler(IRepository<LeaseContract> contracts, IDocumentSequence numbers, ITenantCalendar calendar, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateLeaseCommand, LeaseContractDto>
{
    /// <inheritdoc/>
    public Task<LeaseContractDto> Handle(CreateLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaseContractDto> HandleCoreAsync(CreateLeaseCommand request, CancellationToken cancellationToken)
    {
        var contract = new LeaseContract();
        LeaseContractRules.Apply(contract, request);
        LeaseMeasurer.EnsureConsistent(contract);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        contract.Number = (await numbers.NextAsync(DocumentTypes.Lease, today.Year, cancellationToken).ConfigureAwait(false)).Number;
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaseContractDto>(contract);
    }
}
