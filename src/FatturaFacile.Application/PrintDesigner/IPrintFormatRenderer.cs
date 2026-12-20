// <copyright file="IPrintFormatRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Writes a resolved template in one output format.</summary>
public interface IPrintFormatRenderer
{
    /// <summary>Gets the format this renderer writes, see <see cref="FatturaFacile.Domain.PrintDesigner.PrintOutputFormats"/>.</summary>
    public string Format { get; }

    /// <summary>Renders the model.</summary>
    /// <param name="model">The resolved template.</param>
    /// <returns>The bytes and the page count.</returns>
    public PrintRenderedOutput Render(PrintRenderModel model);
}
