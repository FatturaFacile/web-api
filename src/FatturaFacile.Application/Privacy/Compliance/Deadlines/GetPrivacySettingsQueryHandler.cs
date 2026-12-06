// <copyright file="GetPrivacySettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// Handles <see cref="GetPrivacySettingsQuery"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetPrivacySettingsQueryHandler(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
    : IRequestHandler<GetPrivacySettingsQuery, PrivacySettingsDto>
{
    /// <inheritdoc/>
    public Task<PrivacySettingsDto> Handle(GetPrivacySettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PrivacySettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        return PrivacySettingsDto.For(tenant.PrivacyDeadlineDays());
    }
}
