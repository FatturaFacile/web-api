// <copyright file="ResponsibilityCentersMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the responsibility center entities to their DTOs.</summary>
public sealed class ResponsibilityCentersMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ResponsibilityCentersMappingProfile"/> class.</summary>
    public ResponsibilityCentersMappingProfile()
    {
        _ = CreateMap<ResponsibilityCenter, ResponsibilityCenterDto>()
            .ForMember(d => d.InvestedCapital, o => o.MapFrom(s => s.InvestedCapital.ToString("0.00", CultureInfo.InvariantCulture)))
            .ForMember(d => d.InternalMarkupPct, o => o.MapFrom(s => s.InternalMarkupPct.ToString("0.0000", CultureInfo.InvariantCulture)));
        _ = CreateMap<ResponsibilityCenter, ResponsibilityCenterNodeDto>()
            .IncludeBase<ResponsibilityCenter, ResponsibilityCenterDto>()
            .ForMember(d => d.Children, o => o.Ignore());
        _ = CreateMap<InternalTransfer, InternalTransferDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity.ToString("0.0000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.UnitCost, o => o.MapFrom(s => s.UnitCost.ToString("0.0000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.MarkupPct, o => o.MapFrom(s => s.MarkupPct.ToString("0.0000", CultureInfo.InvariantCulture)))
            .ForMember(d => d.StandardCostAmount, o => o.MapFrom(s => s.StandardCostAmount.ToString("0.00", CultureInfo.InvariantCulture)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => s.Amount.ToString("0.00", CultureInfo.InvariantCulture)))
            .ForMember(d => d.FromCenterCode, o => o.Ignore())
            .ForMember(d => d.FromCenterName, o => o.Ignore())
            .ForMember(d => d.ToCenterCode, o => o.Ignore())
            .ForMember(d => d.ToCenterName, o => o.Ignore());
    }
}
