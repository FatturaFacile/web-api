// <copyright file="UnavailableItalianVatAnnualSummaryRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat.Annual;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// The renderer of a host without a PDF engine: the export answers 503, XML and JSON stay available.
/// </summary>
public sealed class UnavailableItalianVatAnnualSummaryRenderer : IItalianVatAnnualSummaryRenderer
{
    /// <summary>The problem code.</summary>
    public const string UnavailableCode = "italian_vat_annual_pdf_unavailable";

    /// <inheritdoc />
    public Task<byte[]> RenderAsync(ItalianVatAnnualSummary summary, CancellationToken cancellationToken) =>
        Task.FromException<byte[]>(new ServiceUnavailableException(UnavailableCode, "No renderer is configured to print the annual VAT summary."));
}
