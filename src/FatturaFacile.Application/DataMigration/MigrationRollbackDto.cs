// <copyright file="MigrationRollbackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The outcome of a rollback.</summary>
/// <param name="Job">The job.</param>
/// <param name="RevertedRecords">The removed records.</param>
public sealed record MigrationRollbackDto(MigrationJobDto Job, int RevertedRecords);
