// <copyright file="GetPreferencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Handles <see cref="GetPreferencesQuery"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetPreferencesQueryHandler(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
    : IRequestHandler<GetPreferencesQuery, IReadOnlyDictionary<string, JsonElement>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, JsonElement>> Handle(GetPreferencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, JsonElement>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        return tenant.Preferences();
    }
}
