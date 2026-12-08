// <copyright file="IItalianVatAnnualSummaryRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Renders the annual summary as a PDF.
/// </summary>
public interface IItalianVatAnnualSummaryRenderer
{
    /// <summary>Renders the summary.</summary>
    /// <param name="summary">The summary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> RenderAsync(ItalianVatAnnualSummary summary, CancellationToken cancellationToken);
}
