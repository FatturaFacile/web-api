// <copyright file="StoredSafetySheetFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Where and how a safety data sheet file was stored.
/// </summary>
/// <param name="FileName">The safe file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="SizeBytes">The size in bytes.</param>
/// <param name="Path">The relative storage path.</param>
public sealed record StoredSafetySheetFile(string FileName, string MimeType, long SizeBytes, string Path);
