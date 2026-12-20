// <copyright file="PrintLogoFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A stored logo with its bytes, for a download.</summary>
/// <param name="Name">The file name (3f2a....png).</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record PrintLogoFile(string Name, string ContentType, ReadOnlyMemory<byte> Content);
