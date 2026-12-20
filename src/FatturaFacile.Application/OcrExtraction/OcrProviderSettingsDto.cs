// <copyright file="OcrProviderSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The settings of an engine; the API key is never returned.</summary>
/// <param name="Endpoint">The address of the service.</param>
/// <param name="Model">The model of the service.</param>
/// <param name="Languages">The languages to read.</param>
/// <param name="ApiKeySet">True when an API key is stored.</param>
public sealed record OcrProviderSettingsDto(string? Endpoint, string? Model, string? Languages, bool ApiKeySet);
