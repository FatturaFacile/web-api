// <copyright file="GetMigrationTemplateFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BulkOperations;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Downloads the empty template of an entity with one example row.</summary>
/// <param name="EntityType">The entity.</param>
/// <param name="Format">"xlsx" (default) or "csv".</param>
/// <param name="Locale">The language, part of the file name.</param>
public sealed record GetMigrationTemplateFileQuery(string? EntityType, string? Format, string? Locale) : IRequest<BulkFile>;
