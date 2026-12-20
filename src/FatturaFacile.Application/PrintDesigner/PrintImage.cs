// <copyright file="PrintImage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A picture of the letterhead as stored: a PNG or JPEG file.</summary>
/// <param name="Name">The file name.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record PrintImage(string Name, ReadOnlyMemory<byte> Content);
