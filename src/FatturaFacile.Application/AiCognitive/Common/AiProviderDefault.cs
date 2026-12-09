// <copyright file="AiProviderDefault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The defaults of a provider that a tenant does not override (Laravel "config/ai_cognitive.php", "defaults").
/// </summary>
/// <param name="Provider">The provider.</param>
/// <param name="IsLocal">True when the provider runs inside the installation.</param>
/// <param name="Endpoint">The endpoint.</param>
/// <param name="Model">The model for the heavy tasks.</param>
/// <param name="LightModel">The model for the light tasks.</param>
/// <param name="EmbeddingModel">The embedding model.</param>
public sealed record AiProviderDefault(string Provider, bool IsLocal, string? Endpoint, string? Model, string? LightModel, string? EmbeddingModel);
