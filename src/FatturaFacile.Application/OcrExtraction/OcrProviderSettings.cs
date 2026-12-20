// <copyright file="OcrProviderSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The settings of an engine, with the API key in the clear.</summary>
/// <param name="Endpoint">The address of the service.</param>
/// <param name="Model">The model of the service.</param>
/// <param name="ApiKey">The API key.</param>
/// <param name="Languages">The languages to read, such as "ita+deu".</param>
public sealed record OcrProviderSettings(string? Endpoint, string? Model, string? ApiKey, string? Languages);
