// <copyright file="UnavailableItalianVatCuRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat.Cu;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// The renderer of a host without a PDF engine: the certification PDF answers 503.
/// </summary>
public sealed class UnavailableItalianVatCuRenderer : IItalianVatCuRenderer
{
    /// <summary>The problem code.</summary>
    public const string UnavailableCode = "italian_vat_cu_pdf_unavailable";

    /// <inheritdoc />
    public Task<byte[]> RenderAsync(ItalianVatCuDocument document, CancellationToken cancellationToken) =>
        Task.FromException<byte[]>(new ServiceUnavailableException(UnavailableCode, "No renderer is configured to print the Certificazione Unica."));
}
