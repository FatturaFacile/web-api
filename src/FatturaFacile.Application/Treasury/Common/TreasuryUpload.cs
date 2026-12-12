// <copyright file="TreasuryUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>A file sent by the client.</summary>
/// <param name="FileName">The client file name.</param>
/// <param name="Content">The content, truncated just above the size limit.</param>
public sealed record TreasuryUpload(string FileName, ReadOnlyMemory<byte> Content);
