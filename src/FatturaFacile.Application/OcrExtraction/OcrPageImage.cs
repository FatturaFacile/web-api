// <copyright file="OcrPageImage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>A picture that can be placed on a page of a PDF file without being decoded.</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Components">The colour components: 1 for grey, 3 for colour.</param>
/// <param name="IsJpeg">True for a JPEG picture, false for a PNG picture.</param>
/// <param name="Data">The JPEG file, or the compressed pixel data of the PNG file.</param>
public sealed record OcrPageImage(int Width, int Height, int Components, bool IsJpeg, ReadOnlyMemory<byte> Data);
