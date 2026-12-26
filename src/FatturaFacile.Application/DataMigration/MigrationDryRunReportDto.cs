// <copyright file="MigrationDryRunReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DataMigration;

/// <summary>The report of a dry run, at most 250 problems and rows.</summary>
/// <param name="Job">The job.</param>
/// <param name="Summary">The summary.</param>
/// <param name="Errors">The problems.</param>
/// <param name="StagingRows">The rows.</param>
public sealed record MigrationDryRunReportDto(
    MigrationJobDto Job,
    JsonElement? Summary,
    IReadOnlyList<MigrationValidationErrorDto> Errors,
    IReadOnlyList<MigrationStagingRowDto> StagingRows);
