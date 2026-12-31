// <copyright file="GetMigrationCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Gets the source systems, entities and templates.</summary>
/// <param name="SourceSystem">The source filter of the templates.</param>
/// <param name="EntityType">The entity filter of the templates.</param>
public sealed record GetMigrationCatalogQuery(string? SourceSystem, string? EntityType) : IRequest<MigrationCatalogDto>;
