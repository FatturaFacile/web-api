// <copyright file="PrintSvgSolidShader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>One colour everywhere.</summary>
/// <param name="colour">The colour as 0-255 components.</param>
internal sealed class PrintSvgSolidShader((int R, int G, int B) colour) : IPrintSvgShader
{
    private readonly (float R, float G, float B, float A) _colour = (colour.R / 255f, colour.G / 255f, colour.B / 255f, 1f);

    /// <inheritdoc/>
    public (float R, float G, float B, float A) At(double x, double y) => _colour;
}
