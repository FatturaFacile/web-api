// <copyright file="ListChangeRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Handles <see cref="ListChangeRequestsQuery"/>.</summary>
/// <param name="requests">The change requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="views">The views.</param>
/// <param name="guard">The sensitive access guard.</param>
/// <param name="recorder">The access recorder.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListChangeRequestsQueryHandler(
    IRepository<ProfileChangeRequest> requests,
    IRepository<Employee> employees,
    ChangeRequestViews views,
    PayslipAccess guard,
    DossierRecorder recorder,
    IGridQuery gridQuery,
    IUnitOfWork unitOfWork) : IRequestHandler<ListChangeRequestsQuery, GridResult<ProfileChangeRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProfileChangeRequestDto>> Handle(ListChangeRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProfileChangeRequestDto>> HandleCoreAsync(ListChangeRequestsQuery request, CancellationToken cancellationToken)
    {
        await guard.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(requests.Query().OrderByDescending(x => x.CreatedAt), ChangeRequestListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(x => x.EmployeeId).Distinct().ToList() ?? [];
        var names = (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
        await recorder.ReadAsync("*", "change_requests_listed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.Map(x => views.View(x, names.GetValueOrDefault(x.EmployeeId)));
    }
}
