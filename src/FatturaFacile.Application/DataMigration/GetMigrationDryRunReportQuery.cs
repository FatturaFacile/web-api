// <copyright file="GetMigrationDryRunReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Gets the problems and rows of a job.</summary>
/// <param name="Id">The job.</param>
/// <param name="EntityType">The entity filter.</param>
/// <param name="UnresolvedOnly">Whether to hide corrected problems.</param>
public sealed record GetMigrationDryRunReportQuery(Guid Id, string? EntityType, bool UnresolvedOnly) : IRequest<MigrationDryRunReportDto>;
