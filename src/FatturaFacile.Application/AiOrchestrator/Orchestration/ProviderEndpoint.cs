// <copyright file="ProviderEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// Where and how a model is called: the provider, the model, the base address and the key.
/// </summary>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model.</param>
/// <param name="BaseUrl">The base address, without a trailing slash.</param>
/// <param name="ApiKey">The key in clear, or <see langword="null"/>.</param>
public sealed record ProviderEndpoint(string Provider, string Model, string BaseUrl, string? ApiKey)
{
    /// <summary>Gets a copy that calls another model.</summary>
    /// <param name="model">The model.</param>
    /// <returns>The copy.</returns>
    public ProviderEndpoint WithModel(string model) => this with { Model = model };

    /// <inheritdoc/>
    public override string ToString() => $"{Provider}/{Model}";
}
