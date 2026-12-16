// <copyright file="ControllingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Allocations;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Controlling.CostCenters;
using FatturaFacile.Application.Controlling.Jobs;
using FatturaFacile.Application.Controlling.Kpis;
using FatturaFacile.Application.Controlling.Ledger;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the controlling module.</summary>
public sealed class ControllingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ControllingMappingProfile"/> class.</summary>
    public ControllingMappingProfile()
    {
        _ = CreateMap<ControllingCostCenter, CostCenterDto>();
        _ = CreateMap<ControllingJob, JobDto>();
        _ = CreateMap<ControllingLedgerEntry, LedgerEntryDto>();
        _ = CreateMap<FinancialSnapshot, FinancialSnapshotDto>();
        _ = CreateMap<CostAllocationRecipient, AllocationRecipientDto>();
        _ = CreateMap<CostAllocationRule, AllocationRuleDto>();
        _ = CreateMap<CostAllocationRun, AllocationRunDto>();
        _ = CreateMap<ControllingBudgetPlan, BudgetPlanDto>()
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.LinesCount, o => o.Ignore());
        _ = CreateMap<ControllingBudgetLine, BudgetLineDto>();
    }
}
