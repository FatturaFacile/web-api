// <copyright file="ListCompanyMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="ListCompanyMembersQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="members">The rows.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCompanyMembersQueryHandler(CorporateAccess access, IRepository<CompanyMember> members, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCompanyMembersQuery, GridResult<CompanyMemberDto>>
{
    private static readonly GridColumnMap<CompanyMember> Columns = new GridColumnMap<CompanyMember>()
        .Add("role", m => m.Role)
        .Add("user_id", m => m.UserId);

    /// <inheritdoc/>
    public Task<GridResult<CompanyMemberDto>> Handle(ListCompanyMembersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CompanyMemberDto>> HandleCoreAsync(ListCompanyMembersQuery request, CancellationToken cancellationToken)
    {
        var company = await access.RequireAdministeredCompanyAsync(request.CompanyId, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(
            members.Query().Where(r => r.CompanyId == company.Id).OrderBy(r => r.CreatedAt),
            Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Page is { } page
            ? GridResult.FromPage(new GridPagedResult<CompanyMemberDto>(mapper.Map<IReadOnlyList<CompanyMemberDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage))
            : GridResult.FromValues<CompanyMemberDto>(result.Values!);
    }
}
