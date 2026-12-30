// <copyright file="CamtFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>A file chosen by the user; it is read in memory and never stored.</summary>
/// <param name="Name">The file name.</param>
/// <param name="Content">The bytes.</param>
public sealed record CamtFile(string Name, ReadOnlyMemory<byte> Content);
