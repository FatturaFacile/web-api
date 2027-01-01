// <copyright file="SkippedMarginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A change that could not be applied.</summary>
/// <param name="ItemId">The item id.</param>
/// <param name="Reason">The reason.</param>
public sealed record SkippedMarginDto(Guid ItemId, string Reason);
