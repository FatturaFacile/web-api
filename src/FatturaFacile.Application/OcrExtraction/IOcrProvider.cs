// <copyright file="IOcrProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An engine that reads a document and proposes its fields; the built-in one runs inside the application, others sit behind a service.</summary>
public interface IOcrProvider
{
    /// <summary>Gets the name of the engine, one of <see cref="Domain.OcrExtraction.OcrProviders"/>.</summary>
    public string Name { get; }

    /// <summary>Reads a file.</summary>
    /// <param name="request">The file and the settings of the engine.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was read, or the reason the file could not be read.</returns>
    /// <exception cref="OcrProviderException">The engine could not be reached.</exception>
    public Task<OcrProviderResult> ExtractAsync(OcrProviderRequest request, CancellationToken cancellationToken);
}
