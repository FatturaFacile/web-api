// <copyright file="UpdatePreferencesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Handles <see cref="UpdatePreferencesCommand"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePreferencesCommandHandler(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePreferencesCommand, JsonElement>
{
    /// <inheritdoc/>
    public Task<JsonElement> Handle(UpdatePreferencesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JsonElement> HandleCoreAsync(UpdatePreferencesCommand command, CancellationToken cancellationToken)
    {
        if (!TenantPreferenceGroups.IsValid(command.Group))
        {
            throw new EntityNotFoundException("unknown_preference_group", "Unknown preference group.", parameters: null);
        }

        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var stored = tenant.UpdatePreferences(command.Group, PreferenceChecker.Check(command.Group, command.Body).Values);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return stored;
    }
}
