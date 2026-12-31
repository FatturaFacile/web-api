// <copyright file="ListMigrationTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Lists the mapping templates.</summary>
/// <param name="SourceSystem">The source filter.</param>
/// <param name="EntityType">The entity filter.</param>
public sealed record ListMigrationTemplatesQuery(string? SourceSystem, string? EntityType) : IRequest<IReadOnlyList<MigrationTemplateDto>>;
