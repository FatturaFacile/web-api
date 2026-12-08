// <copyright file="SwissVatQuadraturaTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Adds the localized descriptions to a quadratura report.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class SwissVatQuadraturaTranslator(ITranslator translator)
{
    /// <summary>
    /// Translates the description of every check; the message key stays when a translation is missing.
    /// </summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translated report.</returns>
    public Task<QuadraturaReportDto> TranslateAsync(QuadraturaReportDto report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return TranslateCoreAsync(report, cancellationToken);
    }

    private async Task<QuadraturaReportDto> TranslateCoreAsync(QuadraturaReportDto report, CancellationToken cancellationToken)
    {
        List<QuadraturaCheckDto> checks = [];
        foreach (var check in report.Checks)
        {
            var message = await translator.TranslateAsync(check.MessageKey, locale: null, check.Params, cancellationToken).ConfigureAwait(false);
            checks.Add(check with { Message = message ?? check.MessageKey });
        }

        return report with { Checks = checks };
    }
}
