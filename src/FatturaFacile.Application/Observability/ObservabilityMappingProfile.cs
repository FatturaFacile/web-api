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
        _ = CreateMap<AlertIncident, PublicIncidentDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => string.IsNullOrEmpty(s.PublicTitle) ? s.Title : s.PublicTitle))
            .ForMember(d => d.Message, o => o.MapFrom(s => s.PublicMessage));
        _ = CreateMap<Runbook, RunbookDto>()
            .ForMember(d => d.Steps, o => o.MapFrom(s => Items<RunbookStepDto>(s.StepsJson)))
            .ForMember(d => d.Diagnostics, o => o.MapFrom(s => Items<RunbookDiagnosticDto>(s.DiagnosticsJson)))
            .ForMember(d => d.Escalation, o => o.MapFrom(s => Items<EscalationLevelDto>(s.EscalationJson)))
            .ForMember(d => d.Oncall, o => o.MapFrom(s => Oncall(s.OncallJson)))
            .ForMember(d => d.RuleCount, o => o.Ignore());
        _ = CreateMap<MaintenanceWindow, MaintenanceWindowDto>()
            .ForMember(d => d.Components, o => o.MapFrom(s => Items<string>(s.ComponentsJson)));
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

    private static List<T> Items<T>(string? json) => string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<T>>(json) ?? [];

    private static OncallDto? Oncall(string? json) => string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<OncallDto>(json);

    private static string Lower(string value) =>
        string.Create(value.Length, value, static (span, text) => text.AsSpan().ToLowerInvariant(span));
}
