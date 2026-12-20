// <copyright file="PrintRenderEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Picks the renderer of an output format.</summary>
/// <param name="renderers">The renderers.</param>
public sealed class PrintRenderEngine(IEnumerable<IPrintFormatRenderer> renderers)
{
    /// <summary>Renders a resolved template in a format.</summary>
    /// <param name="format">The format: pdf, zpl or escpos.</param>
    /// <param name="model">The resolved template.</param>
    /// <returns>The bytes and the page count.</returns>
    /// <exception cref="ArgumentOutOfRangeException">No renderer writes the format.</exception>
    public PrintRenderedOutput Render(string format, PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(model);
        var renderer = renderers.FirstOrDefault(candidate => string.Equals(candidate.Format, format, StringComparison.Ordinal))
            ?? throw new ArgumentOutOfRangeException(nameof(format), format, "No renderer writes this format.");
        return renderer.Render(model);
    }
}
