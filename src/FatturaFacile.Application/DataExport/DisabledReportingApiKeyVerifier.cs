// <copyright file="DisabledReportingApiKeyVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>Knows no key, so that the feed is closed until API keys exist.</summary>
public sealed class DisabledReportingApiKeyVerifier : IReportingApiKeyVerifier
{
    /// <inheritdoc/>
    public Task<ReportingApiKey?> VerifyAsync(string token, CancellationToken cancellationToken) => Task.FromResult<ReportingApiKey?>(null);
}
