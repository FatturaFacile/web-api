// <copyright file="LeaveViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Adds the names to balances and requests and reveals the protected reason.</summary>
/// <param name="employees">The employees.</param>
/// <param name="types">The leave types.</param>
/// <param name="protector">The protector of the reason.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LeaveViews(IRepository<Employee> employees, IRepository<LeaveType> types, ISecretProtector protector, IMapper mapper)
{
    /// <summary>The names of the employees.</summary>
    /// <param name="ids">The employees.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by identifier.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> EmployeeNamesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);

    /// <summary>Builds the views of requests.</summary>
    /// <param name="requests">The requests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the same order.</returns>
    public Task<IReadOnlyList<LeaveRequestDto>> ViewAsync(IReadOnlyList<LeaveRequest> requests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        return ViewCoreAsync(requests, cancellationToken);
    }

    /// <summary>Builds the view of one request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<LeaveRequestDto> ViewAsync(LeaveRequest request, CancellationToken cancellationToken) =>
        (await ViewAsync([request], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<LeaveRequestDto>> ViewCoreAsync(IReadOnlyList<LeaveRequest> requests, CancellationToken cancellationToken)
    {
        var names = await EmployeeNamesAsync([.. requests.Select(x => x.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        Guid[] typeIds = [.. requests.Select(x => x.LeaveTypeId).Distinct()];
        var typeNames = (await types.ListAsync(x => typeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Name);
        return
        [
            .. requests.Select(x => mapper.Map<LeaveRequestDto>(x) with
            {
                EmployeeName = names.GetValueOrDefault(x.EmployeeId),
                LeaveTypeName = typeNames.GetValueOrDefault(x.LeaveTypeId),
                Reason = x.Reason is null ? null : protector.Unprotect(x.Reason),
            }),
        ];
    }
}
