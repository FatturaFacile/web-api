// <copyright file="RollbackPresetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="RollbackPresetCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="engine">The override engine.</param>
/// <param name="store">The applications.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RollbackPresetCommandHandler(
    LocalizationAccess access,
    OverrideEngine engine,
    TerminologyPresetStore store,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RollbackPresetCommand, PresetRollbackDto>
{
    /// <inheritdoc/>
    public Task<PresetRollbackDto> Handle(RollbackPresetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PresetRollbackDto> HandleCoreAsync(RollbackPresetCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var preset = PresetPlanner.Require(request.Code);
        var active = await store.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var closing = active.Where(a => string.Equals(a.VerticalCode, preset.VerticalCode, StringComparison.Ordinal)).ToList();
        if (closing.Count == 0)
        {
            throw EntityNotFoundException.For("AppliedTerminologyPreset", preset.VerticalCode);
        }

        var supplied = TerminologyPresetStore.Supplied(closing);
        var others = TerminologyPresetStore.Supplied(active.Except(closing));
        var rows = (await engine.TenantRowsAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(r => (r.Locale, r.QualifiedKey));

        // Only the texts still equal to what the preset supplied are removed: later manual changes stay.
        var removed = supplied
            .Where(s => rows.TryGetValue(s.Key, out var row) && string.Equals(row.Value, s.Value, StringComparison.Ordinal))
            .Select(s => rows[s.Key])
            .ToList();

        var restore = new Dictionary<(string Locale, string Key), string>();
        foreach (var application in closing)
        {
            foreach (var (locale, texts) in TerminologyPresetStore.Overwritten(application))
            {
                foreach (var (key, text) in texts)
                {
                    _ = restore.TryAdd((locale, key), text);
                }
            }
        }

        var removedKeys = removed.Select(r => (r.Locale, r.QualifiedKey)).ToHashSet();
        var items = restore
            .Where(r => removedKeys.Contains(r.Key) || !rows.ContainsKey(r.Key))
            .Select(r => new OverrideItem(r.Key.Key, r.Key.Locale, r.Value))
            .ToList();
        var restoredKeys = items.Select(i => (i.LocaleCode!, i.ResourceKey!)).ToHashSet();

        // A key another active preset also supplies goes back to that preset.
        items.AddRange(others
            .Where(o => removedKeys.Contains(o.Key) && !restoredKeys.Contains(o.Key))
            .Select(o => new OverrideItem(o.Key.Key, o.Key.Locale, o.Value)));

        var replaced = items.Select(i => (i.LocaleCode!, i.ResourceKey!)).ToHashSet();
        engine.Remove(removed.Where(r => !replaced.Contains((r.Locale, r.QualifiedKey))));
        var verdicts = await engine.ValidateAsync(items, acknowledged: true, cancellationToken).ConfigureAwait(false);
        _ = await engine.ApplyAsync(verdicts.Where(v => v.WillApply), cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var application in closing)
        {
            store.Close(application, now);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var locales = removed.Select(r => r.Locale).Concat(items.Select(i => i.LocaleCode!));
        var keys = removed.Select(r => r.QualifiedKey).Concat(items.Select(i => i.ResourceKey!));
        var bundles = await engine.PublishAsync(locales, keys, cancellationToken).ConfigureAwait(false);
        return new PresetRollbackDto(
            preset.VerticalCode,
            removed.GroupBy(r => r.Locale, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            restoredKeys.GroupBy(r => r.Item1, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            bundles);
    }
}
