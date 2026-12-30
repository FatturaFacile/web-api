// <copyright file="GetAccountingSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="GetAccountingSettingsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="settings">The accounting settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAccountingSettingsQueryHandler(CorporateAccess access, IRepository<CompanyAccountingSetting> settings, IMapper mapper)
    : IRequestHandler<GetAccountingSettingsQuery, CompanyAccountingSettingDto?>
{
    /// <inheritdoc/>
    public Task<CompanyAccountingSettingDto?> Handle(GetAccountingSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanyAccountingSettingDto?> HandleCoreAsync(GetAccountingSettingsQuery request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.CompanyId, CompanyPermissions.CompaniesView, cancellationToken).ConfigureAwait(false);
        var rows = await settings.ListAsync(s => s.CompanyId == company.Id, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? mapper.Map<CompanyAccountingSettingDto>(rows[0]) : null;
    }
}
