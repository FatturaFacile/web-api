// <copyright file="IItalianVatPrintRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Renders the PDF of a definitive print. The default implementation answers 503 until a host registers a renderer.
/// </summary>
public interface IItalianVatPrintRenderer
{
    /// <summary>
    /// Renders the document.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF bytes.</returns>
    public Task<byte[]> RenderAsync(ItalianVatPrintDocument document, CancellationToken cancellationToken);
}
