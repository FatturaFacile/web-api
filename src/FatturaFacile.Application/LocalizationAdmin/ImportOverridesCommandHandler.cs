// <copyright file="ImportOverridesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ImportOverridesCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="engine">The override engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportOverridesCommandHandler(LocalizationAccess access, OverrideEngine engine, IUnitOfWork unitOfWork) : IRequestHandler<ImportOverridesCommand, OverrideImportDto>
{
    /// <inheritdoc/>
    public Task<OverrideImportDto> Handle(ImportOverridesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string FormatOf(string fileName) => Path.GetExtension(fileName).ToUpperInvariant() switch
    {
        ".XLF" or ".XLIFF" or ".XML" => "xliff",
        ".CSV" or ".TXT" => "csv",
        _ => "json",
    };

    private async Task<OverrideImportDto> HandleCoreAsync(ImportOverridesCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var parsed = OverrideFileParser.Parse(request.Format ?? FormatOf(request.FileName!), request.Content);

        // The last row of a (locale, key) wins.
        var latest = parsed.GroupBy(r => (CustomizerLocales.Find(r.LocaleCode)?.Value ?? r.LocaleCode, r.ResourceKey)).Select(g => g.Last()).ToList();
        var verdicts = await engine.ValidateAsync(latest, request.AcknowledgeFiscalWarning, cancellationToken).ConfigureAwait(false);
        var valid = verdicts.Where(v => string.Equals(v.Status, OverrideVerdict.Valid, StringComparison.Ordinal)).ToList();
        var warnings = verdicts.Where(v => string.Equals(v.Status, OverrideVerdict.Warning, StringComparison.Ordinal)
            || string.Equals(v.Reason, "fiscal_acknowledgement_required", StringComparison.Ordinal)).ToList();
        var rejected = verdicts.Where(v => !v.WillApply && !warnings.Contains(v)).ToList();
        var refused = verdicts.Where(v => !v.WillApply).ToList();
        if (request.Strict && refused.Count > 0)
        {
            throw OverrideEngine.Refusal(refused);
        }

        var applied = 0;
        IReadOnlyDictionary<string, OverrideBundleDto> bundles = new Dictionary<string, OverrideBundleDto>(StringComparer.Ordinal);
        if (!request.DryRun)
        {
            var (saved, reset) = await engine.ApplyAsync(verdicts.Where(v => v.WillApply), cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var touched = saved.Concat(reset).ToList();
            applied = touched.Count;
            bundles = await engine.PublishAsync(touched.Select(t => t.Locale), touched.Select(t => t.Key), cancellationToken).ConfigureAwait(false);
        }

        return new OverrideImportDto(
            request.DryRun,
            new OverrideImportSummaryDto(verdicts.Count, valid.Count, warnings.Count, rejected.Count, applied),
            valid,
            warnings,
            rejected,
            bundles);
    }
}
