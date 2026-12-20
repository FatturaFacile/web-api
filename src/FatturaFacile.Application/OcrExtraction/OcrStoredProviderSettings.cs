// <copyright file="OcrStoredProviderSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The settings of an engine as they are stored: the API key is protected.</summary>
/// <param name="Endpoint">The address of the service.</param>
/// <param name="Model">The model of the service.</param>
/// <param name="ProtectedApiKey">The protected API key.</param>
/// <param name="Languages">The languages to read.</param>
public sealed record OcrStoredProviderSettings(string? Endpoint, string? Model, string? ProtectedApiKey, string? Languages);
