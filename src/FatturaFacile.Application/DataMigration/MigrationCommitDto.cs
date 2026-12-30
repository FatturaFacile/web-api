// <copyright file="MigrationCommitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The outcome of a commit.</summary>
/// <param name="Job">The job.</param>
/// <param name="ImportedRows">The imported rows.</param>
/// <param name="ManifestEntries">The created records.</param>
public sealed record MigrationCommitDto(MigrationJobDto Job, int ImportedRows, int ManifestEntries);
