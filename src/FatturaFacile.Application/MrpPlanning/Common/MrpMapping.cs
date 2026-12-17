// <copyright file="MrpMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Maps the MRP rows.</summary>
public sealed class MrpMapping : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MrpMapping"/> class.</summary>
    public MrpMapping()
    {
        _ = CreateMap<MrpRunExecution, MrpRunDto>();
        _ = CreateMap<MrpActionProposal, MrpProposalDto>()
            .ForMember(d => d.MrpRunId, o => o.MapFrom(s => s.RunId))
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.BomVersionId, o => o.MapFrom(s => s.BomId))
            .ForMember(d => d.PeggedDemandSourceIds, o => o.MapFrom(s => s.Pegging))
            .ForMember(d => d.ExceptionMessages, o => o.MapFrom(s => s.ExceptionCodes()))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore());
        _ = CreateMap<MrpScheduleBlock, MrpBlockDto>()
            .ForMember(d => d.MrpRunId, o => o.MapFrom(s => s.RunId));
    }
}
