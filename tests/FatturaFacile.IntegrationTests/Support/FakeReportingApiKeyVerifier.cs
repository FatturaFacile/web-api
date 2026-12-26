// <copyright file="FakeReportingApiKeyVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataExport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Knows the keys a test registers.</summary>
public sealed class FakeReportingApiKeyVerifier : IReportingApiKeyVerifier
{
    private readonly Dictionary<string, ReportingApiKey> _keys = [];

    /// <summary>Registers a key.</summary>
    /// <param name="token">The token.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="scopes">The scopes.</param>
    public void Add(string token, Guid tenantId, params string[] scopes) => _keys[token] = new ReportingApiKey(tenantId, scopes);

    /// <inheritdoc/>
    public Task<ReportingApiKey?> VerifyAsync(string token, CancellationToken cancellationToken) =>
        Task.FromResult(_keys.GetValueOrDefault(token));
}
