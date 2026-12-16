// <copyright file="PackingLabelFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The carrier label of a parcel, as a file.
/// </summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record PackingLabelFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
