// <copyright file="SaveMigrationTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Saves a reusable column mapping.</summary>
/// <param name="Name">The name.</param>
/// <param name="SourceSystem">The source system.</param>
/// <param name="EntityType">The entity.</param>
/// <param name="ColumnMappings">The column or mapping object of every field.</param>
/// <param name="ValueTransformations">The formats.</param>
public sealed record SaveMigrationTemplateCommand(
    string? Name,
    string? SourceSystem,
    string? EntityType,
    IReadOnlyDictionary<string, JsonElement>? ColumnMappings,
    IReadOnlyDictionary<string, JsonElement>? ValueTransformations) : IRequest<MigrationTemplateDto>, ITransactionalRequest;
