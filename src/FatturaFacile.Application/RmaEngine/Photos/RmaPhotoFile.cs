// <copyright file="RmaPhotoFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// The content of a stored photo.
/// </summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The content type.</param>
public sealed record RmaPhotoFile(ReadOnlyMemory<byte> Content, string ContentType);
