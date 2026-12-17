// <copyright file="ListEmployeeDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="ListEmployeeDocumentsQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListEmployeeDocumentsQueryHandler(IRepository<Employee> employees, IRepository<EmployeeDocument> documents, DocumentAccess access, IGridQuery gridQuery, IUnitOfWork unitOfWork) : IRequestHandler<ListEmployeeDocumentsQuery, GridResult<EmployeeDocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EmployeeDocumentDto>> Handle(ListEmployeeDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EmployeeDocumentDto>> HandleCoreAsync(ListEmployeeDocumentsQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId;
        if (!await employees.AnyAsync(x => x.Id == employeeId, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.EmployeeNotFound();
        }

        var query = documents.Query().Where(x => x.EmployeeId == employeeId && x.IsCurrent).OrderByDescending(x => x.CreatedAt);
        var result = await gridQuery.ExecuteAsync(query, EmployeeDocumentListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        await access.RecordReadAsync(employeeId, "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.Map(access.View);
    }
}
