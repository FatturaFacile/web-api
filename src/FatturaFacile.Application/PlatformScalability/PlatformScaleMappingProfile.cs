// <copyright file="PlatformScaleMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.PlatformScalability;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The maps of the background tasks.</summary>
public sealed class PlatformScaleMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PlatformScaleMappingProfile"/> class.</summary>
    public PlatformScaleMappingProfile()
    {
        _ = CreateMap<BackgroundTask, BackgroundTaskDto>()
            .ForMember(d => d.IsFinal, o => o.MapFrom(s => BackgroundTaskStatuses.IsFinal(s.Status)))
            .ForMember(d => d.Summary, o => o.MapFrom((s, _) => Parse(s.Result)))
            .ForMember(d => d.HasArtifact, o => o.MapFrom(s => s.ArtifactPath != null))
            .ForMember(d => d.HasErrorReport, o => o.MapFrom(s => s.ErrorReportPath != null))
            .ForMember(d => d.CancelRequested, o => o.MapFrom(s => s.CancelRequestedAt != null));
    }

    private static JsonElement? Parse(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}
