// <copyright file="ListDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="ListDossiersQuery"/>.</summary>
/// <param name="employees">The employees dependency.</param>
/// <param name="gridQuery">The gridQuery dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class ListDossiersQueryHandler(IRepository<Employee> employees, IGridQuery gridQuery, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork) : IRequestHandler<ListDossiersQuery, GridResult<EmployeeDossierDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EmployeeDossierDto>> Handle(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<Employee> Search(IQueryable<Employee> query, string term) =>
        query.Where(x => x.FirstName.ToLower().Contains(term) || x.LastName.ToLower().Contains(term) || x.EmployeeNumber.ToLower().Contains(term));

    private async Task<GridResult<EmployeeDossierDto>> HandleCoreAsync(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        var query = employees.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.EmploymentStatus == status);
        }

        if (request.LegalEntityId is { } entity)
        {
            query = query.Where(x => x.LegalEntityId == entity);
        }

        if (request.DepartmentId is { } department)
        {
            query = query.Where(x => x.DepartmentId == department);
        }

        if (request.Search?.Trim().ToLowerInvariant() is { Length: > 0 } term)
        {
            query = Search(query, term);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt), EmployeeListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var page = result.Page is null ? [] : await access.ViewAsync([.. result.Page.Items], cancellationToken).ConfigureAwait(false);
        var views = page.ToDictionary(x => x.Id);
        await recorder.ReadAsync("*", "listed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.Map(x => views[x.Id]);
    }
}
