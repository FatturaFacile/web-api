// <copyright file="RecycleBinTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>A type of the recycle bin.</summary>
/// <param name="Type">The type.</param>
/// <param name="Count">The deleted records.</param>
/// <param name="Purgeable">Whether they can be destroyed.</param>
public sealed record RecycleBinTypeDto(string Type, int Count, bool Purgeable);
