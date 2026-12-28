// <copyright file="MigrationCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>What the migration wizard offers.</summary>
/// <param name="Connectors">The source systems.</param>
/// <param name="Entities">The target entities.</param>
/// <param name="Templates">The mapping templates.</param>
/// <param name="SupportedLocales">The languages.</param>
public sealed record MigrationCatalogDto(
    IReadOnlyList<MigrationConnectorDto> Connectors,
    IReadOnlyList<MigrationEntitySchemaDto> Entities,
    IReadOnlyList<MigrationTemplateDto> Templates,
    IReadOnlyList<string> SupportedLocales);
