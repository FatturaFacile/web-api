// <copyright file="CatalogItemDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>An article with its texts and the offers of every supplier.</summary>
/// <param name="Item">The item.</param>
/// <param name="ImportId">The import id.</param>
/// <param name="LongDescription">The long description.</param>
/// <param name="EtimVersion">The etim version.</param>
/// <param name="IsNetPrice">The is net price.</param>
/// <param name="VatRate">The vat rate.</param>
/// <param name="ValidFrom">The valid from.</param>
/// <param name="CompetingOffers">The competing offers.</param>
public sealed record CatalogItemDetailDto(
    CatalogItemDto Item,
    Guid? ImportId,
    string? LongDescription,
    string? EtimVersion,
    bool IsNetPrice,
    decimal? VatRate,
    DateOnly? ValidFrom,
    IReadOnlyList<CatalogItemDto> CompetingOffers);
