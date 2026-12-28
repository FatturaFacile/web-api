// <copyright file="IReportingApiKeyVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>Verifies the API keys of the reporting feed. Implemented by the API keys of the integrations module.</summary>
public interface IReportingApiKeyVerifier
{
    /// <summary>Verifies a token.</summary>
    /// <param name="token">The token of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The key, or null when the token is unknown, revoked or expired.</returns>
    public Task<ReportingApiKey?> VerifyAsync(string token, CancellationToken cancellationToken);
}
