// <copyright file="OpenApiSpecProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FatturaFacile.Api.Integrations;

/// <summary>
/// Renders the OpenAPI 3.1 document of the running API once per format and keeps it for the life of the process
/// (the Laravel API served the file generated at build time).
/// </summary>
/// <param name="services">The services, which hold the document provider of "v1".</param>
public sealed class OpenApiSpecProvider(IServiceProvider services) : IDisposable
{
    private readonly ConcurrentDictionary<bool, OpenApiSpecFile> _files = new();

    private readonly SemaphoreSlim _gate = new(1, 1);

    /// <summary>Gets the document.</summary>
    /// <param name="yaml">True for YAML, false for JSON.</param>
    /// <param name="cancellationToken">The token of the wait.</param>
    /// <returns>The document.</returns>
    public async Task<OpenApiSpecFile> GetAsync(bool yaml, CancellationToken cancellationToken)
    {
        if (_files.TryGetValue(yaml, out var cached))
        {
            return cached;
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_files.TryGetValue(yaml, out cached))
            {
                cached = await RenderAsync(yaml).ConfigureAwait(false);
                _files[yaml] = cached;
            }

            return cached;
        }
        finally
        {
            _ = _gate.Release();
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _gate.Dispose();

    private async Task<OpenApiSpecFile> RenderAsync(bool yaml)
    {
        // Not tied to one request: the result is shared by all of them.
        var document = await services.GetRequiredKeyedService<IOpenApiDocumentProvider>("v1").GetOpenApiDocumentAsync(CancellationToken.None).ConfigureAwait(false);
        var text = yaml
            ? await document.SerializeAsYamlAsync(OpenApiSpecVersion.OpenApi3_1, CancellationToken.None).ConfigureAwait(false)
            : await document.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1, CancellationToken.None).ConfigureAwait(false);
        var content = Encoding.UTF8.GetBytes(text);
        return new OpenApiSpecFile(content, "\"" + Convert.ToHexStringLower(SHA256.HashData(content)) + "\"");
    }
}
