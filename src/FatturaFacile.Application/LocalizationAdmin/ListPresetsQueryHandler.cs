// <copyright file="ListPresetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ListPresetsQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="store">The applications.</param>
public sealed class ListPresetsQueryHandler(LocalizationAccess access, TerminologyPresetStore store) : IRequestHandler<ListPresetsQuery, IReadOnlyList<PresetDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<PresetDto>> Handle(ListPresetsQuery request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var active = await store.ActiveAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. TerminologyPresets.All.Select(preset =>
            {
                var application = active.LastOrDefault(a => string.Equals(a.VerticalCode, preset.VerticalCode, StringComparison.Ordinal));
                var counts = preset.Dictionaries.ToDictionary(d => d.Key, d => d.Value.Count, StringComparer.Ordinal);
                var summary = application is null ? null : Summarize(application, preset);
                return new PresetDto(
                    preset.VerticalCode,
                    preset.NameKey,
                    preset.DescriptionKey,
                    preset.AutoApplyOnModuleActivation,
                    preset.VersionHash,
                    counts,
                    counts.Values.DefaultIfEmpty().Max(),
                    application is not null,
                    summary);
            }),
        ];
    }

    private static PresetApplicationDto Summarize(AppliedTerminologyPreset application, TerminologyPreset preset)
    {
        var skipped = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(application.SkippedJson) ?? [with(StringComparer.Ordinal)];
        return new PresetApplicationDto(
            application.Id,
            application.AppliedAt,
            application.OverwriteManualOverrides,
            TerminologyPresetStore.Applied(application).Sum(a => a.Value.Count),
            skipped.Sum(k => k.Value.Count),
            !string.Equals(application.VersionHash, preset.VersionHash, StringComparison.Ordinal));
    }
}
