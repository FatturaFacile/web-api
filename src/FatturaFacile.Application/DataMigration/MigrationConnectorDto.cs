// <copyright file="MigrationConnectorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A source system.</summary>
/// <param name="Code">The code.</param>
/// <param name="NameKey">The translation key of the name.</param>
/// <param name="DescriptionKey">The translation key of the description.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="DefaultCurrency">The currency.</param>
/// <param name="SupportedExtensions">The accepted file kinds.</param>
/// <param name="DefaultEntities">The usual entities.</param>
/// <param name="DefaultTransformations">The default formats.</param>
public sealed record MigrationConnectorDto(
    string Code,
    string NameKey,
    string DescriptionKey,
    string Jurisdiction,
    string DefaultCurrency,
    IReadOnlyList<string> SupportedExtensions,
    IReadOnlyList<string> DefaultEntities,
    MigrationTransformations DefaultTransformations);
