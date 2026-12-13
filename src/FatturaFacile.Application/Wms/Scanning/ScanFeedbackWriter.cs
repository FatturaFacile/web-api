// <copyright file="ScanFeedbackWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Turns a verdict into translated feedback ("wms.feedback.{code}").
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class ScanFeedbackWriter(ITranslator translator)
{
    /// <summary>Writes the feedback of a verdict.</summary>
    /// <param name="verdict">The verdict.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The feedback.</returns>
    public Task<ScanFeedbackDto> WriteAsync(ScanVerdict verdict, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(verdict);
        return WriteCoreAsync(verdict, cancellationToken);
    }

    /// <summary>Writes the whole answer of a step.</summary>
    /// <param name="verdict">The verdict.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public async Task<ScanOutcomeDto> OutcomeAsync(ScanVerdict verdict, CancellationToken cancellationToken)
    {
        var feedback = await WriteAsync(verdict, cancellationToken).ConfigureAwait(false);
        return new ScanOutcomeDto(
            !string.Equals(verdict.Signal, WmsScanSignals.Error, StringComparison.Ordinal),
            feedback,
            verdict.Data ?? ScanValues.Of());
    }

    private async Task<ScanFeedbackDto> WriteCoreAsync(ScanVerdict verdict, CancellationToken cancellationToken)
    {
        var parameters = verdict.Parameters?.ToDictionary(
            p => p.Key,
            p => (object?)Convert.ToString(p.Value, CultureInfo.InvariantCulture),
            StringComparer.Ordinal);
        var message = await translator.TranslateAsync("wms.feedback." + verdict.Code, parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? verdict.Code;
        var (haptic, cue) = verdict.Signal switch
        {
            WmsScanSignals.Success => ((IReadOnlyList<int>)[80], "chime_high"),
            WmsScanSignals.Warning => ([150, 80, 150], "beep_double"),
            _ => ([400, 120, 400, 120, 400], "buzz_low"),
        };
        return new ScanFeedbackDto(
            verdict.Signal,
            haptic,
            cue,
            string.Equals(verdict.Signal, WmsScanSignals.Success, StringComparison.Ordinal) ? null : verdict.Code,
            verdict.Code,
            message,
            verdict.Next,
            verdict.Details ?? ScanValues.Of());
    }
}
