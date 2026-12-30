// <copyright file="DataPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A page of a dataset.</summary>
/// <param name="Items">The rows.</param>
/// <param name="Meta">The pagination.</param>
public sealed record DataPageDto(IReadOnlyList<IReadOnlyDictionary<string, object?>> Items, IReadOnlyDictionary<string, object?> Meta);
