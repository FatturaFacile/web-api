// <copyright file="GetF24SummaryPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="GetF24SummaryPdfQuery"/>.</summary>
/// <param name="store">The delegation reader.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="translator">The translator.</param>
public sealed class GetF24SummaryPdfQueryHandler(F24DelegationStore store, ITabularPdfRenderer renderer, ITranslator translator) : IRequestHandler<GetF24SummaryPdfQuery, F24FileDto>
{
    /// <inheritdoc/>
    public Task<F24FileDto> Handle(GetF24SummaryPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24FileDto> HandleCoreAsync(GetF24SummaryPdfQuery request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in F24SummaryPdfContent.Keys)
        {
            labels[key] = await translator.TranslateAsync("treasury.f24_pdf." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? key;
        }

        var pdf = await renderer.RenderAsync(F24SummaryPdfContent.Build(delegation, rows, key => labels[key]), firstPage: 1, cancellationToken).ConfigureAwait(false);
        return new F24FileDto(pdf, FileName(delegation), Hash: null);

        static string FileName(F24Delegation delegation)
        {
            var name = new string([.. delegation.TaxpayerName.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) ? c : '-')]).Trim('-');
            return string.Create(CultureInfo.InvariantCulture, $"f24-{delegation.PaymentDate:yyyy-MM-dd}-{name}.pdf");
        }
    }
}
