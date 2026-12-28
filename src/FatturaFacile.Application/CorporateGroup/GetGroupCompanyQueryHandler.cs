// <copyright file="GetGroupCompanyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="GetGroupCompanyQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sites">The sites.</param>
/// <param name="settings">The accounting settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetGroupCompanyQueryHandler(CorporateAccess access, IRepository<CompanySite> sites, IRepository<CompanyAccountingSetting> settings, IMapper mapper)
    : IRequestHandler<GetGroupCompanyQuery, CompanyDetailDto>
{
    /// <inheritdoc/>
    public Task<CompanyDetailDto> Handle(GetGroupCompanyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanyDetailDto> HandleCoreAsync(GetGroupCompanyQuery request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.Id, CompanyPermissions.CompaniesView, cancellationToken).ConfigureAwait(false);
        var companySites = await sites.ListAsync(s => s.CompanyId == company.Id, cancellationToken).ConfigureAwait(false);
        var accounts = await settings.ListAsync(s => s.CompanyId == company.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanyDetailDto>(company) with
        {
            Sites = mapper.Map<IReadOnlyList<CompanySiteDto>>(companySites.OrderBy(s => s.Code, StringComparer.Ordinal)),
            AccountingSettings = accounts.Count > 0 ? mapper.Map<CompanyAccountingSettingDto>(accounts[0]) : null,
        };
    }
}
