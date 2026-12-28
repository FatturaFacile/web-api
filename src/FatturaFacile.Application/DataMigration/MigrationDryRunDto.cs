// <copyright file="MigrationDryRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The outcome of a dry run.</summary>
/// <param name="Job">The job.</param>
/// <param name="Summary">The summary.</param>
public sealed record MigrationDryRunDto(MigrationJobDto Job, MigrationDryRunSummary Summary);
