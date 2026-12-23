// <copyright file="IPrintSvgShader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The paint of a filled area: the colour at a point of the raster.</summary>
internal interface IPrintSvgShader
{
    /// <summary>Gets the colour of a pixel.</summary>
    /// <param name="x">The horizontal position in pixels.</param>
    /// <param name="y">The vertical position in pixels.</param>
    /// <returns>The colour and its opacity, components from 0 to 1.</returns>
    public (float R, float G, float B, float A) At(double x, double y);
}
