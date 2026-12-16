// <copyright file="GetLeaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="GetLeaseQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="versions">The versions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetLeaseQueryHandler(IRepository<LeaseContract> contracts, IRepository<LeaseScheduleVersion> versions, IMapper mapper)
    : IRequestHandler<GetLeaseQuery, LeaseContractDto>
{
    /// <inheritdoc/>
    public Task<LeaseContractDto> Handle(GetLeaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaseContractDto> HandleCoreAsync(GetLeaseQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        var found = await versions.ListAsync(v => v.LeaseContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaseContractDto>(contract) with { Versions = [.. found.OrderBy(v => v.VersionNumber).Select(mapper.Map<LeaseVersionDto>)] };
    }
}
