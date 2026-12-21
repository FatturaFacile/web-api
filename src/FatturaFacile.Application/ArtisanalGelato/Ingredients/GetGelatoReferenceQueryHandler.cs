// <copyright file="GetGelatoReferenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Handles <see cref="GetGelatoReferenceQuery"/>.
/// </summary>
public sealed class GetGelatoReferenceQueryHandler : IRequestHandler<GetGelatoReferenceQuery, GelatoReferenceDto>
{
    private static readonly string[] ReferenceLocales = ["it", "de", "fr", "en"];

    /// <inheritdoc/>
    public Task<GelatoReferenceDto> Handle(GetGelatoReferenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var categories = GelatoRecipeCategories.All
            .Select(c => new GelatoReferenceCategoryDto
            {
                Code = c,
                Bands = GelatoRecipeCategories.Bands(c),
                Frozen = GelatoRecipeCategories.IsFrozen(c),
            })
            .ToList();

        var allergens = ReferenceLocales.ToDictionary(
            locale => locale,
            GelatoAllergenCatalog.Names,
            StringComparer.Ordinal);

        var temperingCurves = GelatoTemperingCurveCatalog.Types.ToDictionary(
            type => type,
            GelatoTemperingCurveCatalog.Curve,
            StringComparer.Ordinal);

        return Task.FromResult(new GelatoReferenceDto
        {
            Categories = categories,
            Allergens = allergens,
            TemperingCurves = temperingCurves,
            CurveTemperatures = GelatoRecipeBalancingEngine.CurveTemperatures,
        });
    }
}
