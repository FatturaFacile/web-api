// <copyright file="NoticeFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A file generated for a notice: its PDF or its export package.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The name to download it as.</param>
/// <param name="ContentType">The media type.</param>
public sealed record NoticeFileDto(ReadOnlyMemory<byte> Content, string FileName, string ContentType);
