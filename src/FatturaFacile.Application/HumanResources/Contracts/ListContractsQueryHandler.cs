// <copyright file="ListContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Handles <see cref="ListContractsQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="access">The contract access.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListContractsQueryHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, ContractAccess access, IGridQuery gridQuery, HrAudit audit, IUnitOfWork unitOfWork) : IRequestHandler<ListContractsQuery, GridResult<EmploymentContractDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EmploymentContractDto>> Handle(ListContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EmploymentContractDto>> HandleCoreAsync(ListContractsQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId;
        if (!await employees.AnyAsync(x => x.Id == employeeId, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.EmployeeNotFound();
        }

        var query = contracts.Query().Where(x => x.EmployeeId == employeeId).OrderByDescending(x => x.StartDate);
        var result = await gridQuery.ExecuteAsync(query, ContractListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        await audit.ReadAsync(employeeId.ToString("D"), "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var views = result.IsValues ? [] : await access.ViewAsync(result.Page!.Items, cancellationToken).ConfigureAwait(false);
        var byId = views.ToDictionary(x => x.Id);
        return result.Map(x => byId[x.Id]);
    }
}
