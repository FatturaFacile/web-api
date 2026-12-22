// <copyright file="MemberCardPdfDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Rendered PDF payload for a member's digital membership card.
/// </summary>
/// <param name="Content">The PDF binary bytes.</param>
/// <param name="FileName">The sanitized download filename.</param>
public sealed record MemberCardPdfDto(ReadOnlyMemory<byte> Content, string FileName);
