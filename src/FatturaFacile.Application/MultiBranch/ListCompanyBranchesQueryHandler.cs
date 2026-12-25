// <copyright file="ListCompanyBranchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="ListCompanyBranchesQuery"/>.</summary>
/// <param name="branches">The branches.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The branch views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCompanyBranchesQueryHandler(IRepository<Branch> branches, ICompanyBranchProvider scope, IGridQuery gridQuery, BranchViews views, IMapper mapper)
    : IRequestHandler<ListCompanyBranchesQuery, GridResult<CompanyBranchDto>>
{
    private static readonly GridColumnMap<Branch> Columns = new GridColumnMap<Branch>()
        .Add("branch_code", b => b.BranchCode)
        .Add("name", b => b.Name)
        .Add("branch_type", b => b.BranchType)
        .Add("canton_code", b => b.CantonCode)
        .Add("address_city", b => b.AddressCity)
        .Add("is_active", b => b.IsActive)
        .Add("is_headquarters", b => b.IsHeadquarters);

    /// <inheritdoc/>
    public Task<GridResult<CompanyBranchDto>> Handle(ListCompanyBranchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CompanyBranchDto>> HandleCoreAsync(ListCompanyBranchesQuery request, CancellationToken cancellationToken)
    {
        var query = branches.Query();
        if (scope.Branches.BranchIds is { } visible)
        {
            query = query.Where(b => visible.Contains(b.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): a StringComparison cannot be translated by either provider.
            var term = request.Search.Trim().ToLower();
            query = query.Where(b => b.BranchCode.ToLower().Contains(term) || b.Name.ToLower().Contains(term) || (b.AddressCity != null && b.AddressCity.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(b => b.IsActive == active);
        }

        if (request.BranchType is { } code)
        {
            var type = BranchTypeCodes.FromCode(code);
            query = query.Where(b => b.BranchType == type);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(b => b.IsHeadquarters).ThenBy(b => b.BranchCode),
            Columns,
            request.Grid,
            q => q.ProjectTo<CompanyBranchDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var items = await views.WithActivityCodesAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CompanyBranchDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
