// <copyright file="MigrationEntitySchemaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A target entity.</summary>
/// <param name="Code">The code.</param>
/// <param name="LabelKey">The translation key of the label.</param>
/// <param name="Fields">The fields.</param>
public sealed record MigrationEntitySchemaDto(string Code, string LabelKey, IReadOnlyList<MigrationFieldDto> Fields);
