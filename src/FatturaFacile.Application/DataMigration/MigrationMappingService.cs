// <copyright file="MigrationMappingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>Detects the mapping of every entity of a file.</summary>
/// <param name="templates">The templates.</param>
public sealed class MigrationMappingService(MigrationTemplateCatalog templates)
{
    /// <summary>The rows looked at to detect columns and formats.</summary>
    public const int SampleRows = 5;

    /// <summary>Fills the mappings and formats of a file description.</summary>
    /// <param name="metadata">The description with the columns.</param>
    /// <param name="source">The source system.</param>
    /// <param name="samples">The first rows of every entity.</param>
    /// <param name="templateId">The chosen template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DetectAsync(
        MigrationMetadata metadata,
        MigrationSource source,
        IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> samples,
        Guid? templateId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(samples);
        return DetectCoreAsync(metadata, source, samples, templateId, cancellationToken);
    }

    private async Task DetectCoreAsync(
        MigrationMetadata metadata,
        MigrationSource source,
        IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> samples,
        Guid? templateId,
        CancellationToken cancellationToken)
    {
        var transformations = source.Transformations();
        metadata.MappingsByEntity.Clear();
        metadata.MatchedTemplateId = null;
        foreach (var (entity, headers) in metadata.HeadersByEntity)
        {
            var sample = samples.TryGetValue(entity, out var rows) ? rows : [];
            var template = await templates.ResolveAsync(templateId, source.Code, entity, cancellationToken).ConfigureAwait(false);
            metadata.MatchedTemplateId ??= template?.Id;
            metadata.MappingsByEntity[entity] = MigrationColumnDetector.Detect(entity, headers, sample, template?.Mappings);
            MigrationColumnDetector.Refine(transformations, sample);
        }

        metadata.ValueTransformations = transformations;
    }
}
