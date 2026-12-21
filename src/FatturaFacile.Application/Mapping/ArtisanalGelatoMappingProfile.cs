// <copyright file="ArtisanalGelatoMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ArtisanalGelato;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Ingredients;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.ArtisanalGelato.Orders;
using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile for the artisanal gelato module entities and DTOs.
/// </summary>
public sealed class ArtisanalGelatoMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ArtisanalGelatoMappingProfile"/> class.
    /// </summary>
    public ArtisanalGelatoMappingProfile()
    {
        _ = CreateMap<GelatoTechnicalIngredient, GelatoIngredientDto>()
            .ForMember(d => d.Name, o => o.MapFrom(s => ArtisanalGelatoJson.ReadStringMap(s.NameJson)))
            .ForMember(d => d.Allergens, o => o.MapFrom(s => ArtisanalGelatoJson.ReadStringList(s.AllergensJson)));

        _ = CreateMap<GelatoPasteurizationChurnLot, GelatoLotDto>()
            .ForMember(d => d.HaccpReadings, o => o.MapFrom(s =>
                s.HaccpReadingsJson == null ? null : ArtisanalGelatoJson.ReadList<GelatoHaccpReadingDto>(s.HaccpReadingsJson)))
            .ForMember(d => d.HaccpFindings, o => o.MapFrom(s =>
                s.HaccpFindingsJson == null ? null : ArtisanalGelatoJson.ReadStringList(s.HaccpFindingsJson)));

        _ = CreateMap<GelatoOrder, GelatoOrderDto>()
            .ForMember(d => d.Components, o => o.MapFrom(s => ArtisanalGelatoJson.ReadList<GelatoOrderComponentDto>(s.ComponentsJson)));

        _ = CreateMap<GelatoBalancedRecipe, GelatoRecipeDto>()
            .ForMember(d => d.Name, o => o.MapFrom(s => ArtisanalGelatoJson.ReadStringMap(s.NameJson)))
            .ForMember(d => d.Metrics, o => o.MapFrom(s => ArtisanalGelatoJson.ReadElement(s.MetricsJson)))
            .ForMember(d => d.Allergens, o => o.MapFrom(s =>
                s.AllergensJson == null ? null : ArtisanalGelatoJson.ReadStringList(s.AllergensJson)))
            .ForMember(d => d.Dietary, o => o.MapFrom(s => ArtisanalGelatoJson.ReadElement(s.DietaryJson)))
            .ForMember(d => d.Lines, o => o.Ignore());

        _ = CreateMap<GelatoRecipeLine, GelatoRecipeLineDto>();

        _ = CreateMap<GelatoChocolateGanacheSpec, GelatoGanacheSpecDto>()
            .ForMember(d => d.TemperingCurve, o => o.MapFrom(s => ArtisanalGelatoJson.ReadElement(s.TemperingCurveJson)));

        _ = CreateMap<GelatoScaleReading, GelatoScaleReadingDto>();

        _ = CreateMap<GelatoShowcaseIngredientBook, GelatoShowcaseBookDto>()
            .ForMember(d => d.Payload, o => o.MapFrom(s => ArtisanalGelatoJson.ReadElement(s.PayloadJson)));
    }
}
