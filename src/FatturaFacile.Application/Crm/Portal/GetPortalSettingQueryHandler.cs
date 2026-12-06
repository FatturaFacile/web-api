// <copyright file="GetPortalSettingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Handles <see cref="GetPortalSettingQuery"/>.
/// </summary>
/// <param name="settings">The portal setting repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPortalSettingQueryHandler(IRepository<PortalSetting> settings, ITenantProvider tenants, IMapper mapper)
    : IRequestHandler<GetPortalSettingQuery, PortalSettingDto>
{
    /// <inheritdoc/>
    public Task<PortalSettingDto> Handle(GetPortalSettingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PortalSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0
            ? mapper.Map<PortalSettingDto>(rows[0])
            : new PortalSettingDto(
                Id: null,
                TenantId: tenants.TenantId,
                PortalSlug: null,
                CustomDomain: null,
                LogoUrl: null,
                FaviconUrl: null,
                PrimaryColor: null,
                SecondaryColor: null,
                SupportEmail: null,
                PrivacyPolicyUrl: null,
                RequireOtp: false,
                AllowPartialPayments: false,
                CreatedAt: null,
                UpdatedAt: null);
    }
}
