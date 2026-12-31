// <copyright file="GetLocaleSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="GetLocaleSettingsQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="tenants">The companies.</param>
public sealed class GetLocaleSettingsQueryHandler(LocalizationAccess access, IRepository<Tenant> tenants) : IRequestHandler<GetLocaleSettingsQuery, LocaleSettingsDto>
{
    /// <inheritdoc/>
    public async Task<LocaleSettingsDto> Handle(GetLocaleSettingsQuery request, CancellationToken cancellationToken)
    {
        var id = access.GetTenantId();
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("Tenant", id);
        return LocaleSettingsDto.From(tenant.ReadLocaleSettings());
    }
}
