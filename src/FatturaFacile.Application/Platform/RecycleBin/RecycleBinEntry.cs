// <copyright file="RecycleBinEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>A deleted record as the persistence layer reads it.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Label">A readable name.</param>
/// <param name="DeletedAt">When it was deleted.</param>
public sealed record RecycleBinEntry(Guid Id, string Label, DateTime? DeletedAt);
