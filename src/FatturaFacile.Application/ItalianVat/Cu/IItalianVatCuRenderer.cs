// <copyright file="IItalianVatCuRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Renders the certification of a recipient as a PDF.
/// </summary>
public interface IItalianVatCuRenderer
{
    /// <summary>Renders the certification.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> RenderAsync(ItalianVatCuDocument document, CancellationToken cancellationToken);
}
