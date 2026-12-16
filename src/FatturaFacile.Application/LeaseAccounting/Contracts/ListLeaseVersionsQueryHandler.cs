// <copyright file="ListLeaseVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="ListLeaseVersionsQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="versions">The versions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLeaseVersionsQueryHandler(IRepository<LeaseContract> contracts, IRepository<LeaseScheduleVersion> versions, IMapper mapper)
    : IRequestHandler<ListLeaseVersionsQuery, IReadOnlyList<LeaseVersionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaseVersionDto>> Handle(ListLeaseVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeaseVersionDto>> HandleCoreAsync(ListLeaseVersionsQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        var found = await versions.ListAsync(v => v.LeaseContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(v => v.VersionNumber).Select(mapper.Map<LeaseVersionDto>)];
    }
}
