// <copyright file="CancelLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="CancelLeaseCommand"/>: only a draft can be cancelled.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelLeaseCommandHandler(IRepository<LeaseContract> contracts, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CancelLeaseCommand, LeaseContractDto>
{
    /// <inheritdoc/>
    public Task<LeaseContractDto> Handle(CancelLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaseContractDto> HandleCoreAsync(CancelLeaseCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (!string.Equals(contract.Status, LeaseCatalog.Draft, StringComparison.Ordinal))
        {
            throw LeaseErrors.Transition(contract.Status, LeaseCatalog.Cancelled);
        }

        contract.Status = LeaseCatalog.Cancelled;
        contract.CancelledAt = clock.UtcNow;
        contract.CancellationReason = request.Reason.Value;
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaseContractDto>(contract);
    }
}
