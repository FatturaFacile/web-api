// <copyright file="ListEmergencyContactsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Handles <see cref="ListEmergencyContactsQuery"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="access">The master data access.</param>
public sealed class ListEmergencyContactsQueryHandler(IRepository<EmergencyContact> contacts, MasterDataAccess access) : IRequestHandler<ListEmergencyContactsQuery, IReadOnlyList<EmergencyContactDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EmergencyContactDto>> Handle(ListEmergencyContactsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EmergencyContactDto>> HandleCoreAsync(ListEmergencyContactsQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employeeId = employee.Id;
        var found = await contacts.ListAsync(x => x.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.Priority).ThenBy(x => x.CreatedAt).Select(access.View)];
    }
}
