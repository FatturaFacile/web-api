// <copyright file="OcrProviderSettingsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The settings of an engine as the client sends them.</summary>
/// <param name="Endpoint">The address of the service.</param>
/// <param name="Model">The model of the service.</param>
/// <param name="ApiKey">The API key; absent keeps the stored key, blank removes it.</param>
/// <param name="Languages">The languages to read, such as "ita+deu".</param>
public sealed record OcrProviderSettingsInput(string? Endpoint, string? Model, Optional<string?> ApiKey, string? Languages);
