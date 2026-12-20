// <copyright file="PrintSvgSubpath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A run of connected points of an SVG path.</summary>
/// <param name="Points">The points.</param>
/// <param name="Closed">Whether the run ends with a close command.</param>
internal sealed record PrintSvgSubpath(List<(double X, double Y)> Points, bool Closed);
