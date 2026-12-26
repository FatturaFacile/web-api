// <copyright file="ApiKeyReportingVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataExport;

namespace FatturaFacile.Application.Integrations;

/// <summary>Verifies the API keys of the reporting feed with the keys of the integrations.</summary>
/// <param name="authenticator">The authenticator.</param>
public sealed class ApiKeyReportingVerifier(ApiKeyAuthenticator authenticator) : IReportingApiKeyVerifier
{
    /// <inheritdoc/>
    public async Task<ReportingApiKey?> VerifyAsync(string token, CancellationToken cancellationToken) =>
        await authenticator.AuthenticateAsync(token, cancellationToken).ConfigureAwait(false) is { } key
            ? new ReportingApiKey(key.TenantId, key.Scopes)
            : null;
}
