// <copyright file="ExportOverridesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ExportOverridesQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="engine">The override engine.</param>
/// <param name="dictionaries">The dictionaries.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportOverridesQueryHandler(LocalizationAccess access, OverrideEngine engine, TranslationDictionaries dictionaries, IDateTimeProvider clock)
    : IRequestHandler<ExportOverridesQuery, TranslationFileDto>
{
    /// <inheritdoc/>
    public Task<TranslationFileDto> Handle(ExportOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TranslationFileDto> HandleCoreAsync(ExportOverridesQuery request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var only = CustomizerLocales.Find(request.Locale);
        var all = string.Equals(request.Scope, "all", StringComparison.Ordinal);
        var stored = (await engine.TenantRowsAsync(cancellationToken).ConfigureAwait(false)).ToLookup(r => r.Locale, StringComparer.Ordinal);
        var rows = new List<OverrideFileRow>();
        foreach (var locale in only is null ? LocaleCode.Supported : [only])
        {
            var system = await dictionaries.SystemAsync(locale, cancellationToken).ConfigureAwait(false);
            var targets = all
                ? await dictionaries.EffectiveAsync(locale, cancellationToken).ConfigureAwait(false)
                : stored[locale.Value].ToDictionary(r => r.QualifiedKey, r => r.Value, StringComparer.Ordinal);
            rows.AddRange(targets
                .Where(t => string.IsNullOrEmpty(request.Module) || string.Equals(OverrideModules.Of(t.Key), request.Module, StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Key, StringComparer.Ordinal)
                .Select(t => new OverrideFileRow(locale.Value, t.Key, OverrideModules.Of(t.Key), system.GetValueOrDefault(t.Key) ?? string.Empty, t.Value)));
        }

        var now = clock.UtcNow;
        var name = "translations-" + now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        return request.Format switch
        {
            "json" => new TranslationFileDto(OverrideFileWriter.Json(access.GetTenantId(), now, rows), "application/json", name + ".json"),
            "csv" => new TranslationFileDto(OverrideFileWriter.Csv(rows), "text/csv; charset=utf-8", name + ".csv"),
            _ => new TranslationFileDto(OverrideFileWriter.Xliff(request.XliffVersion ?? "1.2", only?.Value ?? "en", rows), "application/xliff+xml", name + ".xlf"),
        };
    }
}
