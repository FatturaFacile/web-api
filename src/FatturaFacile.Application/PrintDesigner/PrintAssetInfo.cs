// <copyright file="PrintAssetInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A stored picture of the letterhead of a company, as the file store lists it.</summary>
/// <param name="Path">The path relative to the directory of the company, with forward slashes (logos/3f2a.png).</param>
/// <param name="Length">The size in bytes.</param>
/// <param name="ModifiedAt">When the file was last written, in UTC.</param>
public sealed record PrintAssetInfo(string Path, long Length, DateTimeOffset ModifiedAt);
