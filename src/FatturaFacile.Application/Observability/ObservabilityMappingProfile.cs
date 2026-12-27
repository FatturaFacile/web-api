// <copyright file="ObservabilityMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Observability;

/// <summary>The observability mappings.</summary>
public sealed class ObservabilityMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ObservabilityMappingProfile"/> class.</summary>
    public ObservabilityMappingProfile()
    {
        _ = CreateMap<ConnectorCheck, ConnectorCheckDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Ok ? ConnectorStates.Operational : ConnectorStates.Outage));
        _ = CreateMap<AlertRule, AlertRuleDto>()
            .ForMember(d => d.Channels, o => o.MapFrom(s => Channels(s.ChannelsJson)))
            .ForMember(d => d.OpenIncidents, o => o.Ignore());
        _ = CreateMap<AlertIncident, AlertIncidentDto>();
        _ = CreateMap<SloObjective, SloObjectiveDto>();
        _ = CreateMap<EndpointSample, TracedRequestDto>();
        _ = CreateMap<SlowQueryCapture, TracedQueryDto>()
            .ForMember(d => d.Sql, o => o.MapFrom(s => s.SqlText));
        _ = CreateMap<TechnicalErrorLog, TracedLogDto>()
            .ForMember(d => d.Timestamp, o => o.MapFrom(s => s.OccurredAt))
            .ForMember(d => d.Level, o => o.MapFrom(s => Lower(s.Severity)))
            .ForMember(d => d.Route, o => o.MapFrom(s => s.RequestRoute));
    }

    private static List<AlertChannelDto> Channels(string json) => JsonSerializer.Deserialize<List<AlertChannelDto>>(json) ?? [];

    private static string Lower(string value) =>
        string.Create(value.Length, value, static (span, text) => text.AsSpan().ToLowerInvariant(span));
}
