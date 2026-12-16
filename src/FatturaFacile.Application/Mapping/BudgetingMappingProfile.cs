// <copyright file="BudgetingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the budgeting module.</summary>
public sealed class BudgetingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="BudgetingMappingProfile"/> class.</summary>
    public BudgetingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<BudgetVersion, BudgetVersionDto>()
            .ForMember(d => d.IsFormal, o => o.MapFrom(s => BudgetVersionRules.IsFormal(s.VersionType)))
            .ForMember(d => d.SeasonalWeights, o => o.MapFrom((s, _) => BudgetNumbers.ReadList(s.SeasonalWeightsJson)))
            .ForMember(d => d.LinesCount, o => o.Ignore())
            .ForMember(d => d.DriversCount, o => o.Ignore())
            .ForMember(d => d.TotalAmount, o => o.Ignore())
            .ForMember(d => d.Approvals, o => o.Ignore());
        _ = CreateMap<BudgetApproval, BudgetApprovalDto>();
        _ = CreateMap<BudgetLine, BudgetLineDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => BudgetNumbers.Amount(s.Amount)))
            .ForMember(d => d.Quantity, o => o.MapFrom((s, _) => BudgetNumbers.Quantity(s.Quantity)))
            .ForMember(d => d.UnitPrice, o => o.MapFrom((s, _) => BudgetNumbers.Price(s.UnitPrice)));
    }
}
