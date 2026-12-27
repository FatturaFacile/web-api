// <copyright file="PresetPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Plans what applying a preset would do.</summary>
/// <param name="engine">The override engine.</param>
/// <param name="store">The applications.</param>
public sealed class PresetPlanner(OverrideEngine engine, TerminologyPresetStore store)
{
    /// <summary>Gets a preset or fails with 404.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The preset.</returns>
    /// <exception cref="EntityNotFoundException">No preset has the code.</exception>
    public static TerminologyPreset Require(string code) =>
        TerminologyPresets.Find(code) ?? throw EntityNotFoundException.For("TerminologyPreset", code);

    /// <summary>Judges every text of a preset.</summary>
    /// <param name="preset">The preset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Per text: its verdict and the manual company text, when any.</returns>
    public Task<IReadOnlyList<(OverrideVerdict Verdict, string? Manual)>> PlanAsync(TerminologyPreset preset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(preset);
        return PlanCoreAsync(preset, cancellationToken);
    }

    private async Task<IReadOnlyList<(OverrideVerdict Verdict, string? Manual)>> PlanCoreAsync(TerminologyPreset preset, CancellationToken cancellationToken)
    {
        var items = preset.Dictionaries
            .SelectMany(d => d.Value.Select(e => new OverrideItem(e.Key, d.Key, e.Value)))
            .ToList();
        var verdicts = await engine.ValidateAsync(items, acknowledged: false, cancellationToken).ConfigureAwait(false);
        var rows = (await engine.TenantRowsAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(r => (r.Locale, r.QualifiedKey), r => r.Value);
        var supplied = await store.SuppliedAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. verdicts.Select(v =>
            {
                var key = (v.LocaleCode, v.ResourceKey);
                var manual = rows.TryGetValue(key, out var stored) && !(supplied.TryGetValue(key, out var text) && string.Equals(text, stored, StringComparison.Ordinal))
                    ? stored
                    : null;
                return (v, manual);
            }),
        ];
    }
}
