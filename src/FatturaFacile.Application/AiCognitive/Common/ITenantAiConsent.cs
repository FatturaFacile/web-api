// <copyright file="ITenantAiConsent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The consent of the current tenant to external AI providers (Laravel "TenantAiConsentInterface").
/// </summary>
public interface ITenantAiConsent
{
    /// <summary>Determines whether the tenant allows hosted providers. No stored choice means no consent.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when hosted providers may be used.</returns>
    public Task<bool> AllowsExternalProvidersAsync(CancellationToken cancellationToken);
}
