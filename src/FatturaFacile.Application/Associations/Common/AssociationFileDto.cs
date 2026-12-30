// <copyright file="AssociationFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>A file to download.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="FileName">The file name.</param>
public sealed record AssociationFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
