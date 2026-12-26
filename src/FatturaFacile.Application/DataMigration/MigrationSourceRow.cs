// <copyright file="MigrationSourceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>One row read from a file.</summary>
/// <param name="EntityType">The target entity.</param>
/// <param name="Identifier">The identifier in the source system.</param>
/// <param name="Values">The values by column.</param>
public sealed record MigrationSourceRow(string EntityType, string? Identifier, IReadOnlyDictionary<string, string> Values);
