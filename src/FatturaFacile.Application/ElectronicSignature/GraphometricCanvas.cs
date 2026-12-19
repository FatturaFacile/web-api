// <copyright file="GraphometricCanvas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The writing area of a graphometric capture.</summary>
/// <param name="Width">The width in pixels, from 100 to 4000.</param>
/// <param name="Height">The height in pixels, from 40 to 2000.</param>
public sealed record GraphometricCanvas(int? Width, int? Height);
