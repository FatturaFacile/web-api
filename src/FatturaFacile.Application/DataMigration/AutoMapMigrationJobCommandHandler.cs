// <copyright file="AutoMapMigrationJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="AutoMapMigrationJobCommand"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="mappings">The column detection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AutoMapMigrationJobCommandHandler(MigrationJobStore store, IRepository<MigrationStagingRow> rows, MigrationMappingService mappings, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AutoMapMigrationJobCommand, MigrationJobDto>
{
    /// <inheritdoc/>
    public Task<MigrationJobDto> Handle(AutoMapMigrationJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static MigrationColumnMapping Mapping(JsonElement element, bool required)
    {
        var mapping = new MigrationColumnMapping { Required = required };
        if (element.ValueKind == JsonValueKind.String)
        {
            (mapping.SourceColumn, mapping.Confidence) = (element.GetString(), 1m);
        }
        else if (element.ValueKind == JsonValueKind.Object)
        {
            (mapping.SourceColumn, mapping.DefaultValue, mapping.Confidence) = (Text(element, "source_column"), Text(element, "default_value"), 1m);
        }

        return mapping;
    }

    private static void Override(MigrationTransformations target, IReadOnlyDictionary<string, JsonElement> source)
    {
        string? Read(string key) => source.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        target.DateFormat = Read("date_format") ?? target.DateFormat;
        target.DecimalSeparator = Read("decimal_separator") ?? target.DecimalSeparator;
        target.ThousandSeparator = Read("thousand_separator") ?? target.ThousandSeparator;
        target.CurrencyDefault = Read("currency_default") ?? target.CurrencyDefault;
    }

    private async Task<MigrationJobDto> HandleCoreAsync(AutoMapMigrationJobCommand request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        MigrationJobStore.EnsureOpen(job);
        var metadata = MigrationJson.Read<MigrationMetadata>(job.MetadataJson);
        var jobId = job.Id;
        var samples = (await rows.ListAsync(r => r.MigrationJobId == jobId, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.RowIndex)
            .GroupBy(r => r.EntityType, StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g => g.Take(MigrationMappingService.SampleRows).Select(r => (IReadOnlyDictionary<string, string>)MigrationJson.Read<Dictionary<string, string>>(r.RawJson)).ToList(),
                StringComparer.Ordinal);
        var source = MigrationSources.Find(job.SourceSystem)!;
        await mappings.DetectAsync(metadata, source, samples, request.TemplateId ?? metadata.MatchedTemplateId, cancellationToken).ConfigureAwait(false);

        foreach (var (entity, fields) in request.MappingsByEntity ?? new Dictionary<string, Dictionary<string, JsonElement>>(StringComparer.Ordinal))
        {
            metadata.MappingsByEntity[entity] = MigrationSchema.Of(entity)
                .Where(f => fields.ContainsKey(f.Field))
                .ToDictionary(f => f.Field, f => Mapping(fields[f.Field], f.Required), StringComparer.Ordinal);
        }

        if (request.ValueTransformations is { } overrides)
        {
            Override(metadata.ValueTransformations, overrides);
        }

        job.MetadataJson = MigrationJson.Serialize(metadata);
        job.Status = MigrationJobStatuses.Mapped;
        job.DryRunPassed = false;
        job.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MigrationJobDto>(job);
    }
}
