// <copyright file="DisposalFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A file that was destroyed by a disposal.</summary>
/// <param name="Sequence">The position of the file in the package.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Sha256">The SHA-256 of the file.</param>
/// <param name="SizeBytes">The size of the file, in bytes.</param>
public sealed record DisposalFileDto(int Sequence, string FileName, string Sha256, long SizeBytes);
