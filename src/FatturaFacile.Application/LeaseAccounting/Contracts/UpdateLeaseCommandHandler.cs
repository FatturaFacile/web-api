// <copyright file="UpdateLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="UpdateLeaseCommand"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateLeaseCommandHandler(IRepository<LeaseContract> contracts, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateLeaseCommand, LeaseContractDto>
{
    /// <inheritdoc/>
    public Task<LeaseContractDto> Handle(UpdateLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaseContractDto> HandleCoreAsync(UpdateLeaseCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (!string.Equals(contract.Status, LeaseCatalog.Draft, StringComparison.Ordinal))
        {
            throw LeaseErrors.OnlyDraftEditable(contract.Status);
        }

        LeaseContractRules.Apply(contract, request);
        LeaseMeasurer.EnsureConsistent(contract);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaseContractDto>(contract);
    }
}
