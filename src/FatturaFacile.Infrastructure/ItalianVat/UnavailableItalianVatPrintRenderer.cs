// <copyright file="UnavailableItalianVatPrintRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat.Prints;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// The default PDF renderer of the definitive prints: none is configured, so the download answers 503.
/// </summary>
public sealed class UnavailableItalianVatPrintRenderer : IItalianVatPrintRenderer
{
    /// <summary>The problem code.</summary>
    public const string UnavailableCode = "italian_vat_pdf_unavailable";

    /// <inheritdoc/>
    public Task<byte[]> RenderAsync(ItalianVatPrintDocument document, CancellationToken cancellationToken) =>
        Task.FromException<byte[]>(new ServiceUnavailableException(UnavailableCode, "No renderer is configured to print the VAT register."));
}
