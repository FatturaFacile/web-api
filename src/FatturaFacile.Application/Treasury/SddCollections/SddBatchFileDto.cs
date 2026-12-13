// <copyright file="SddBatchFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The exported pain.008 file.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The XML.</param>
/// <param name="Hash">The SHA-256.</param>
public sealed record SddBatchFileDto(string FileName, string Content, string Hash);
