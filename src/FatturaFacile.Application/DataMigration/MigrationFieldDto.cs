// <copyright file="MigrationFieldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A field of a target entity.</summary>
/// <param name="Field">The field.</param>
/// <param name="Required">Whether it is mandatory.</param>
/// <param name="Type">The kind of value.</param>
/// <param name="Sample">An example.</param>
/// <param name="LabelKey">The translation key of the label.</param>
public sealed record MigrationFieldDto(string Field, bool Required, string Type, string Sample, string LabelKey);
