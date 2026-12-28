// <copyright file="TaxFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A file to download.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="FileName">The file name.</param>
public sealed record TaxFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
