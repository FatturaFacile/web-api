// <copyright file="DmsCaptureCorner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A corner of the page found by the scanner, in pixels.</summary>
/// <param name="X">The horizontal position.</param>
/// <param name="Y">The vertical position.</param>
public sealed record DmsCaptureCorner(decimal? X, decimal? Y);
