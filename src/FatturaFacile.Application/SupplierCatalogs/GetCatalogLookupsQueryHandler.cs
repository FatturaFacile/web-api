// <copyright file="GetCatalogLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Handles <see cref="GetCatalogLookupsQuery"/>.</summary>
public sealed class GetCatalogLookupsQueryHandler : IRequestHandler<GetCatalogLookupsQuery, CatalogLookupsDto>
{
    /// <inheritdoc/>
    public Task<CatalogLookupsDto> Handle(GetCatalogLookupsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new CatalogLookupsDto(
            CatalogVocabulary.ImportFormats,
            CatalogVocabulary.ImportStatuses,
            CatalogVocabulary.RuleTypes,
            CatalogVocabulary.Strategies,
            CatalogVocabulary.PriceUnits,
            CatalogImporter.DefaultDiffThreshold));
}
