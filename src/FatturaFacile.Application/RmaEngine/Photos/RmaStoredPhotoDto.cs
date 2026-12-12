// <copyright file="RmaStoredPhotoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// The metadata of a stored photo; lines and inspection logs keep it.
/// </summary>
/// <param name="Path">The storage path.</param>
/// <param name="Name">The name of the uploaded file.</param>
/// <param name="Mime">The content type.</param>
/// <param name="Size">The size, in bytes.</param>
/// <param name="Kind">Who took the photo ("customer" or "warehouse").</param>
/// <param name="UploadedAt">When the photo was uploaded.</param>
public sealed record RmaStoredPhotoDto(string Path, string Name, string Mime, int Size, string Kind, DateTime UploadedAt);
