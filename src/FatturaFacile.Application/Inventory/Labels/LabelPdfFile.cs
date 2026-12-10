// <copyright file="LabelPdfFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// A rendered sheet of labels.
/// </summary>
/// <param name="Content">The PDF bytes.</param>
/// <param name="FileName">The suggested file name.</param>
/// <param name="Inline">Whether the file is displayed in the browser instead of downloaded.</param>
public sealed record LabelPdfFile(ReadOnlyMemory<byte> Content, string FileName, bool Inline);
