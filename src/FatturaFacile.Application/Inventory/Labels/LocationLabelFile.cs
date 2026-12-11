// <copyright file="LocationLabelFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// A sheet of bin location labels.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record LocationLabelFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
