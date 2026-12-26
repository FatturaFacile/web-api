// <copyright file="MigrationTemplateCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DataMigration;

/// <summary>The built-in presets, derived from the field aliases, and the saved templates of the tenant.</summary>
/// <param name="templates">The saved templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MigrationTemplateCatalog(IRepository<MigrationMappingTemplate> templates, IMapper mapper)
{
    /// <summary>Lists the templates: presets first.</summary>
    /// <param name="sourceSystem">The source filter.</param>
    /// <param name="entityType">The entity filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates.</returns>
    public async Task<IReadOnlyList<MigrationTemplateDto>> ListAsync(string? sourceSystem, string? entityType, CancellationToken cancellationToken)
    {
        var presets = MigrationSources.All
            .SelectMany(s => s.DefaultEntities.Select(e => Preset(s, e)))
            .Where(p => (sourceSystem is null || string.Equals(p.SourceSystem, sourceSystem, StringComparison.Ordinal)) && (entityType is null || string.Equals(p.EntityType, entityType, StringComparison.Ordinal)))
            .OrderBy(p => p.Name, StringComparer.Ordinal);
        var saved = (await templates.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .Where(t => (sourceSystem is null || string.Equals(t.SourceSystem, sourceSystem, StringComparison.Ordinal)) && (entityType is null || string.Equals(t.EntityType, entityType, StringComparison.Ordinal)))
            .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase);
        return [.. presets, .. saved.Select(mapper.Map<MigrationTemplateDto>)];
    }

    /// <summary>Gets the mapping to apply to an entity: the chosen template, else the newest saved one.</summary>
    /// <param name="templateId">The chosen template.</param>
    /// <param name="sourceSystem">The source.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template id and mapping, or null.</returns>
    public async Task<(Guid Id, Dictionary<string, MigrationColumnMapping> Mappings)?> ResolveAsync(Guid? templateId, string sourceSystem, string entity, CancellationToken cancellationToken)
    {
        var saved = await templates.ListAsync(t => t.EntityType == entity, cancellationToken).ConfigureAwait(false);
        var match = saved.FirstOrDefault(t => t.Id == templateId)
            ?? saved.Where(t => string.Equals(t.SourceSystem, sourceSystem, StringComparison.Ordinal)).OrderByDescending(t => t.UpdatedAt).FirstOrDefault();
        return match is null ? null : (match.Id, MigrationJson.Read<Dictionary<string, MigrationColumnMapping>>(match.ColumnMappingsJson));
    }

    private static MigrationTemplateDto Preset(MigrationSource source, string entity)
    {
        var mappings = MigrationSchema.Of(entity).ToDictionary(
            f => f.Field,
            f => new MigrationColumnMapping { SourceColumn = f.Aliases.Count > 0 ? f.Aliases[0] : f.Field, Required = f.Required, Confidence = 1m },
            StringComparer.Ordinal);
        return new MigrationTemplateDto
        {
            Id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(source.Code + "|" + entity)).AsSpan(0, 16)),
            Name = $"{source.Code} - {entity}",
            SourceSystem = source.Code,
            EntityType = entity,
            ColumnMappingsJson = MigrationJson.Element(MigrationJson.Serialize(mappings)),
            ValueTransformationsJson = MigrationJson.Element(MigrationJson.Serialize(source.Transformations())),
            IsSystemPreset = true,
        };
    }
}
