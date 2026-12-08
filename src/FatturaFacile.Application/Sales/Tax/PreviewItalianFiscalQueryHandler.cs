// <copyright file="PreviewItalianFiscalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Sales.Fiscal;
using MediatR;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Handles <see cref="PreviewItalianFiscalQuery"/>: nothing is saved.
/// </summary>
/// <param name="resolver">The input resolver.</param>
/// <param name="translator">The translator of the warnings.</param>
public sealed class PreviewItalianFiscalQueryHandler(ItalianFiscalInputResolver resolver, ITranslator translator)
    : IRequestHandler<PreviewItalianFiscalQuery, FiscalPreviewDto>
{
    /// <inheritdoc />
    public Task<FiscalPreviewDto> Handle(PreviewItalianFiscalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPreviewDto> HandleCoreAsync(PreviewItalianFiscalQuery query, CancellationToken cancellationToken)
    {
        var input = await resolver.ResolveAsync(query, cancellationToken).ConfigureAwait(false);
        var result = ItalianFiscalCalculator.Calculate(input);
        List<string> warnings = [];
        foreach (var line in result.ZeroRateLinesWithoutNature)
        {
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["line"] = line };
            var text = await translator.TranslateAsync("tax.warnings.zero_rate_without_natura", locale: null, parameters, cancellationToken).ConfigureAwait(false);
            warnings.Add(text ?? string.Create(CultureInfo.InvariantCulture, $"Line {line} has a 0% VAT rate without a natura code."));
        }

        if (result.Input.SplitPayment)
        {
            var text = await translator.TranslateAsync("tax.warnings.split_payment_customer", locale: null, parameters: null, cancellationToken).ConfigureAwait(false);
            warnings.Add(text ?? "Split payment is usually reserved for public administrations and listed companies; check the customer.");
        }

        return FiscalPreviewDto.From(result, warnings);
    }
}
