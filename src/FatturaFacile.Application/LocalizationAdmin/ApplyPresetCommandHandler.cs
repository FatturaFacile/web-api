// <copyright file="ApplyPresetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ApplyPresetCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="planner">The planner.</param>
/// <param name="engine">The override engine.</param>
/// <param name="store">The applications.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyPresetCommandHandler(
    LocalizationAccess access,
    PresetPlanner planner,
    OverrideEngine engine,
    TerminologyPresetStore store,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ApplyPresetCommand, PresetApplyDto>
{
    /// <inheritdoc/>
    public Task<PresetApplyDto> Handle(ApplyPresetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Set(Dictionary<string, Dictionary<string, string>> target, OverrideVerdict verdict, string value)
    {
        if (!target.TryGetValue(verdict.LocaleCode, out var texts))
        {
            target[verdict.LocaleCode] = texts = [with(StringComparer.Ordinal)];
        }

        texts[verdict.ResourceKey] = value;
    }

    private async Task<PresetApplyDto> HandleCoreAsync(ApplyPresetCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var preset = PresetPlanner.Require(request.Code);
        var plan = await planner.PlanAsync(preset, cancellationToken).ConfigureAwait(false);
        var accepted = new List<OverrideVerdict>();
        var skipped = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        var overwritten = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (var (verdict, manual) in plan)
        {
            var keepsManual = manual is not null && !request.OverwriteManualOverrides;
            var kept = keepsManual ? "manual_override" : null;
            var reason = verdict.WillApply ? kept : verdict.Reason;
            if (reason is not null)
            {
                Set(skipped, verdict, reason);
                continue;
            }

            if (manual is not null)
            {
                Set(overwritten, verdict, manual);
            }

            accepted.Add(verdict);
        }

        var appliedCounts = accepted.GroupBy(v => v.LocaleCode, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        var overwrittenCounts = overwritten.ToDictionary(o => o.Key, o => o.Value.Count, StringComparer.Ordinal);
        var (saved, reset) = await engine.ApplyAsync(accepted, cancellationToken).ConfigureAwait(false);

        // Applying again replaces the previous application; what it had removed stays restorable.
        var now = clock.UtcNow;
        var active = await store.ActiveAsync(cancellationToken).ConfigureAwait(false);
        foreach (var previous in active.Where(a => string.Equals(a.VerticalCode, preset.VerticalCode, StringComparison.Ordinal)))
        {
            foreach (var (locale, texts) in TerminologyPresetStore.Overwritten(previous))
            {
                foreach (var (key, text) in texts)
                {
                    if (!overwritten.TryGetValue(locale, out var restorable))
                    {
                        overwritten[locale] = restorable = [with(StringComparer.Ordinal)];
                    }

                    _ = restorable.TryAdd(key, text);
                }
            }

            store.Close(previous, now);
        }

        await store.AddAsync(
            new AppliedTerminologyPreset
            {
                VerticalCode = preset.VerticalCode,
                AppliedByUserId = access.GetUserId(),
                OverwriteManualOverrides = request.OverwriteManualOverrides,
                AppliedJson = JsonSerializer.Serialize(accepted.GroupBy(v => v.LocaleCode, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Select(v => v.ResourceKey).ToList(), StringComparer.Ordinal)),
                SkippedJson = JsonSerializer.Serialize(skipped),
                OverwrittenJson = JsonSerializer.Serialize(overwritten),
                VersionHash = preset.VersionHash,
                AppliedAt = now,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var touched = saved.Concat(reset).ToList();
        var bundles = await engine.PublishAsync(touched.Select(t => t.Locale), touched.Select(t => t.Key), cancellationToken).ConfigureAwait(false);
        return new PresetApplyDto(
            preset.VerticalCode,
            appliedCounts,
            skipped.ToDictionary(s => s.Key, s => (IReadOnlyDictionary<string, string>)s.Value, StringComparer.Ordinal),
            overwrittenCounts,
            bundles);
    }
}
