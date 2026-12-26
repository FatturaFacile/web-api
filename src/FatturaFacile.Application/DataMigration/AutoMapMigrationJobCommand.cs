// <copyright file="AutoMapMigrationJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Maps the columns again, with optional overrides.</summary>
/// <param name="Id">The job.</param>
/// <param name="TemplateId">The template to apply.</param>
/// <param name="MappingsByEntity">The mappings replacing the detected ones: entity, then field, then a column or an object.</param>
/// <param name="ValueTransformations">The formats replacing the detected ones.</param>
public sealed record AutoMapMigrationJobCommand(
    Guid Id,
    Guid? TemplateId,
    IReadOnlyDictionary<string, Dictionary<string, JsonElement>>? MappingsByEntity,
    IReadOnlyDictionary<string, JsonElement>? ValueTransformations) : IRequest<MigrationJobDto>, ITransactionalRequest;
