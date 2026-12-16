// <copyright file="GetLeaseScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="GetLeaseScheduleQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="versions">The versions.</param>
/// <param name="lines">The schedule rows.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetLeaseScheduleQueryHandler(
    IRepository<LeaseContract> contracts,
    IRepository<LeaseScheduleVersion> versions,
    IRepository<LeaseScheduleLine> lines,
    IMapper mapper)
    : IRequestHandler<GetLeaseScheduleQuery, IReadOnlyList<LeaseLineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaseLineDto>> Handle(GetLeaseScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeaseLineDto>> HandleCoreAsync(GetLeaseScheduleQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        IReadOnlyList<LeaseScheduleLine> rows;
        if (request.VersionNumber is { } number)
        {
            var found = await versions.ListAsync(v => v.LeaseContractId == contract.Id && v.VersionNumber == number, cancellationToken).ConfigureAwait(false);
            var versionId = found.Count > 0 ? found[0].Id : throw LeaseErrors.VersionNotFound();
            rows = await lines.ListAsync(l => l.ScheduleVersionId == versionId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rows = await lines.ListAsync(l => l.LeaseContractId == contract.Id && l.Status != LeaseCatalog.Superseded, cancellationToken).ConfigureAwait(false);
        }

        return [.. rows.OrderBy(l => l.PeriodNumber).Select(mapper.Map<LeaseLineDto>)];
    }
}
