// <copyright file="NativeOcrProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The engine that runs inside the application: the text of the file is read by the document manager and the fields are found by its extraction rules.</summary>
/// <param name="engine">The text engine of the document manager.</param>
/// <param name="driver">The extraction rules.</param>
public sealed class NativeOcrProvider(IDmsOcrEngine engine, IDmsExtractionDriver driver) : IOcrProvider
{
    /// <summary>The reason given when the file has no text.</summary>
    public const string NoTextReason = "no_text";

    /// <inheritdoc/>
    public string Name => OcrProviders.Native;

    /// <inheritdoc/>
    public Task<OcrProviderResult> ExtractAsync(OcrProviderRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExtractCoreAsync(request, cancellationToken);
    }

    private async Task<OcrProviderResult> ExtractCoreAsync(OcrProviderRequest request, CancellationToken cancellationToken)
    {
        var read = await engine.ReadAsync(request.Content, request.ContentType, cancellationToken).ConfigureAwait(false);
        if (read.FailureReason is not null)
        {
            return OcrProviderResult.Failed(Name, read.FailureReason);
        }

        if (string.IsNullOrWhiteSpace(read.Text))
        {
            return OcrProviderResult.Failed(Name, NoTextReason);
        }

        var proposal = await driver.ProposeAsync(read.Text, cancellationToken).ConfigureAwait(false);
        return new OcrProviderResult(Name, read.Text, proposal.Fields, read.Confidence, read.PageCount, TokensUsed: 0, FailureReason: null);
    }
}
