// <copyright file="PrintDecodedImage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A picture ready to be written in a PDF: a JPEG stream as it is, or 8-bit samples with an optional alpha channel.</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Components">The colour components of a sample: 1 (gray) or 3 (RGB).</param>
/// <param name="IsJpeg">Whether <paramref name="Data"/> is a complete JPEG stream (DCT) rather than raw samples.</param>
/// <param name="Data">The JPEG stream or the raw samples row by row.</param>
/// <param name="Alpha">The 8-bit opacity of every pixel, or empty for an opaque picture.</param>
public sealed record PrintDecodedImage(int Width, int Height, int Components, bool IsJpeg, ReadOnlyMemory<byte> Data, ReadOnlyMemory<byte> Alpha);
