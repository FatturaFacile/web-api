// <copyright file="SddMandateMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the SDD mandates.</summary>
public sealed class SddMandateMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="SddMandateMappingProfile"/> class.</summary>
    public SddMandateMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<SddMandate, SddMandateDto>()
            .ForCtorParam(nameof(SddMandateDto.HasDocument), options => options.MapFrom(mandate => mandate.DocumentPath != null))
            .ForCtorParam(nameof(SddMandateDto.Events), options => options.MapFrom(_ => (IReadOnlyList<SddMandateEventDto>?)null));
        _ = CreateMap<SddMandateEvent, SddMandateEventDto>()
            .ForCtorParam(nameof(SddMandateEventDto.Payload), options => options.MapFrom(entry => ReadPayload(entry.Payload)));
    }

    private static JsonElement? ReadPayload(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}
