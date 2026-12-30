// <copyright file="SaveMigrationTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="SaveMigrationTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveMigrationTemplateCommandHandler(IRepository<MigrationMappingTemplate> templates, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<SaveMigrationTemplateCommand, MigrationTemplateDto>
{
    /// <inheritdoc/>
    public Task<MigrationTemplateDto> Handle(SaveMigrationTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private async Task<MigrationTemplateDto> HandleCoreAsync(SaveMigrationTemplateCommand request, CancellationToken cancellationToken)
    {
        // Only the known fields and their two settings are kept.
        var mappings = MigrationSchema.Of(request.EntityType!)
            .Where(f => request.ColumnMappings!.ContainsKey(f.Field))
            .ToDictionary(
                f => f.Field,
                f =>
                {
                    var value = request.ColumnMappings![f.Field];
                    return new MigrationColumnMapping
                    {
                        SourceColumn = value.ValueKind == JsonValueKind.String ? value.GetString() : Text(value, "source_column"),
                        DefaultValue = Text(value, "default_value"),
                        Required = f.Required,
                        Confidence = 1m,
                    };
                },
                StringComparer.Ordinal);
        var template = new MigrationMappingTemplate
        {
            Name = request.Name!.Trim(),
            SourceSystem = request.SourceSystem!,
            EntityType = request.EntityType!,
            ColumnMappingsJson = MigrationJson.Serialize(mappings),
            TransformationsJson = MigrationJson.Serialize(request.ValueTransformations ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal)),
        };
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MigrationTemplateDto>(template);
    }
}
