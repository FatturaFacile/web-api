// <copyright file="ObservabilityMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Observability;

namespace FatturaFacile.Application.Observability;

/// <summary>The observability mappings.</summary>
public sealed class ObservabilityMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ObservabilityMappingProfile"/> class.</summary>
    public ObservabilityMappingProfile()
    {
        _ = CreateMap<ConnectorCheck, ConnectorCheckDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Ok ? ConnectorStates.Operational : ConnectorStates.Outage));
    }
}
