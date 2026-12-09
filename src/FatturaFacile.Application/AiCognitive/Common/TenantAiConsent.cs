// <copyright file="TenantAiConsent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Reads the consent of the tenant from "tenant_ai_settings" (Laravel "TenantAiConsent"): no row means no consent.
/// </summary>
/// <param name="settings">The stored choices.</param>
public sealed class TenantAiConsent(IRepository<TenantAiSetting> settings) : ITenantAiConsent
{
    /// <inheritdoc/>
    public Task<bool> AllowsExternalProvidersAsync(CancellationToken cancellationToken) =>
        settings.AnyAsync(s => s.ExternalProvidersEnabled, cancellationToken);
}
