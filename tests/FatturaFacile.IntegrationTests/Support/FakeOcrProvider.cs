// <copyright file="FakeOcrProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>An external engine for the tests: it reads a text with the word FAKE, is down for a text with DOWN and cannot read anything else.</summary>
public sealed class FakeOcrProvider : IOcrProvider
{
    /// <summary>Gets the API key the engine received last.</summary>
    public static string? LastApiKey { get; private set; }

    /// <inheritdoc/>
    public string Name => OcrProviders.Tesseract;

    /// <inheritdoc/>
    public Task<OcrProviderResult> ExtractAsync(OcrProviderRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var text = Encoding.UTF8.GetString(request.Content.Span);
        LastApiKey = request.Settings.ApiKey ?? LastApiKey;
        if (text.Contains("DOWN", StringComparison.Ordinal))
        {
            throw new OcrProviderException("provider_down");
        }

        if (!text.Contains("FAKE", StringComparison.Ordinal))
        {
            return Task.FromResult(OcrProviderResult.Failed(Name, "unreadable"));
        }

        var fields = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["invoice_number"] = "T-9",
            ["document_date"] = "2026-04-02",
            ["total_amount"] = "50.00",
            ["currency"] = "EUR",
        };
        return Task.FromResult(new OcrProviderResult(Name, text, fields, 90m, 1, 120, null));
    }
}
