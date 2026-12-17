// <copyright file="ListResidencePermitsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="ListResidencePermitsQuery"/>.</summary>
/// <param name="permits">The permits.</param>
/// <param name="access">The master data access.</param>
public sealed class ListResidencePermitsQueryHandler(IRepository<ResidencePermit> permits, MasterDataAccess access) : IRequestHandler<ListResidencePermitsQuery, IReadOnlyList<ResidencePermitDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ResidencePermitDto>> Handle(ListResidencePermitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ResidencePermitDto>> HandleCoreAsync(ListResidencePermitsQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employeeId = employee.Id;
        var found = await permits.ListAsync(x => x.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.ExpiresOn).ThenByDescending(x => x.CreatedAt).Select(access.View)];
    }
}
