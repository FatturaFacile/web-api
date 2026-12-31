// <copyright file="ChildcareFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A file to download.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="FileName">The file name.</param>
public sealed record ChildcareFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
