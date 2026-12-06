// <copyright file="ListBranchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Branches;

/// <summary>
/// Handles <see cref="ListBranchesQuery"/>: only the branches accessible to the caller are listed.
/// </summary>
/// <param name="branches">The branches.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBranchesQueryHandler(IRepository<Branch> branches, ICompanyBranchProvider scope, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBranchesQuery, GridResult<BranchDto>>
{
    private static readonly GridColumnMap<Branch> Columns = new GridColumnMap<Branch>()
        .Add("id", b => b.Id)
        .Add("company_id", b => b.CompanyId)
        .Add("branch_code", b => b.BranchCode)
        .Add("name", b => b.Name)
        .Add("branch_type", b => b.BranchType)
        .Add("canton_code", b => b.CantonCode)
        .Add("address_city", b => b.AddressCity)
        .Add("address_country", b => b.AddressCountry)
        .Add("is_active", b => b.IsActive)
        .Add("is_headquarters", b => b.IsHeadquarters);

    /// <inheritdoc/>
    public Task<GridResult<BranchDto>> Handle(ListBranchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var query = branches.Query();
        if (scope.Branches.AccessibleBranchIds is { } accessible)
        {
            query = query.Where(b => accessible.Contains(b.Id));
        }

        return gridQuery.ExecuteAsync(
            query.OrderBy(b => b.BranchCode),
            Columns,
            request.Grid,
            q => q.ProjectTo<BranchDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
