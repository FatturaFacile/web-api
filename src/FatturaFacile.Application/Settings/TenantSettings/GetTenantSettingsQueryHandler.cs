// <copyright file="GetTenantSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Handles <see cref="GetTenantSettingsQuery"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetTenantSettingsQueryHandler(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IMapper mapper)
    : IRequestHandler<GetTenantSettingsQuery, TenantSettingsDto>
{
    /// <inheritdoc/>
    public Task<TenantSettingsDto> Handle(GetTenantSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TenantSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        return mapper.Map<TenantSettingsDto>(tenant);
    }
}
