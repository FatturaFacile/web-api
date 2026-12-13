// <copyright file="SddMandateDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>The signed mandate file.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The bytes.</param>
public sealed record SddMandateDocumentDto(string FileName, ReadOnlyMemory<byte> Content);
