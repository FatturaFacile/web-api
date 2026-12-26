// <copyright file="CreateMigrationJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Uploads a file, stages its rows and proposes the column mapping. No business record is written.</summary>
/// <param name="SourceSystem">The source system.</param>
/// <param name="TargetEntities">The entities to migrate.</param>
/// <param name="LegalEntityId">The company.</param>
/// <param name="TemplateId">The mapping template.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file.</param>
public sealed record CreateMigrationJobCommand(
    string? SourceSystem,
    IReadOnlyList<string> TargetEntities,
    Guid? LegalEntityId,
    Guid? TemplateId,
    string? FileName,
    ReadOnlyMemory<byte>? Content) : IRequest<MigrationJobDto>, ITransactionalRequest;
