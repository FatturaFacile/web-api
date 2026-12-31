// <copyright file="PreviewPresetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="PreviewPresetQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="planner">The planner.</param>
/// <param name="dictionaries">The dictionaries.</param>
public sealed class PreviewPresetQueryHandler(LocalizationAccess access, PresetPlanner planner, TranslationDictionaries dictionaries)
    : IRequestHandler<PreviewPresetQuery, IReadOnlyList<PresetPreviewRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PresetPreviewRowDto>> Handle(PreviewPresetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Status(OverrideVerdict verdict, string? manual, string? current)
    {
        if (!verdict.WillApply)
        {
            return verdict.Reason!;
        }

        var unmanaged = string.Equals(current, verdict.Value, StringComparison.Ordinal) ? "unchanged" : "will_apply";
        return manual is null ? unmanaged : "manual_override";
    }

    private async Task<IReadOnlyList<PresetPreviewRowDto>> HandleCoreAsync(PreviewPresetQuery request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var preset = PresetPlanner.Require(request.Code);
        var only = CustomizerLocales.Find(request.Locale)?.Value;
        var plan = await planner.PlanAsync(preset, cancellationToken).ConfigureAwait(false);
        var current = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        var rows = new List<PresetPreviewRowDto>();
        foreach (var (verdict, manual) in plan.Where(p => only is null || string.Equals(p.Verdict.LocaleCode, only, StringComparison.Ordinal)))
        {
            if (!current.TryGetValue(verdict.LocaleCode, out var effective))
            {
                effective = await dictionaries.EffectiveAsync(LocaleCode.Parse(verdict.LocaleCode), cancellationToken).ConfigureAwait(false);
                current[verdict.LocaleCode] = effective;
            }

            var value = effective.GetValueOrDefault(verdict.ResourceKey);
            var status = Status(verdict, manual, value);
            rows.Add(new PresetPreviewRowDto(verdict.ResourceKey, verdict.LocaleCode, verdict.ModuleScope, value, verdict.Value, manual, status));
        }

        return rows;
    }
}
