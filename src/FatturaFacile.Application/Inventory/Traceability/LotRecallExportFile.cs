// <copyright file="LotRecallExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// An exported recall dossier.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record LotRecallExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
