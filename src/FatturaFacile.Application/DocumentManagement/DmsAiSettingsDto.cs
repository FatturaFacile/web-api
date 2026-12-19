// <copyright file="DmsAiSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The AI settings of the document manager.</summary>
/// <param name="ExternalProvidersEnabled">True when the company allows hosted AI providers.</param>
public sealed record DmsAiSettingsDto(bool ExternalProvidersEnabled);
