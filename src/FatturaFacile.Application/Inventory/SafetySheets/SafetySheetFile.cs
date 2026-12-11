// <copyright file="SafetySheetFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// A safety data sheet file to store or to stream: an uploaded revision or a download.
/// </summary>
/// <param name="FileName">The client file name.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record SafetySheetFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
