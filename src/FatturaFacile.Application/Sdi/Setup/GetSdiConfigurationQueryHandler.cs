// <copyright file="GetSdiConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Handles <see cref="GetSdiConfigurationQuery"/>. Reading never creates the row.
/// </summary>
/// <param name="configurations">The configurations.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class GetSdiConfigurationQueryHandler(
    IRepository<SdiConfiguration> configurations,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
    : IRequestHandler<GetSdiConfigurationQuery, SdiConfigurationDto>
{
    /// <inheritdoc />
    public Task<SdiConfigurationDto> Handle(GetSdiConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SdiConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var stored = await configurations.ListAsync(c => c.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return SdiConfigurationPresenter.Present(stored.Count > 0 ? stored[0] : new SdiConfiguration(), tenant);
    }
}
