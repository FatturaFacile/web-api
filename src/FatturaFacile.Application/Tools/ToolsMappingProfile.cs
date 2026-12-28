// <copyright file="ToolsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Tools;

namespace FatturaFacile.Application.Tools;

/// <summary>The mappings of the "Tools" section.</summary>
public sealed class ToolsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ToolsMappingProfile"/> class.</summary>
    public ToolsMappingProfile()
    {
        _ = CreateMap<ToolDocument, ToolDocumentSummaryDto>();
        _ = CreateMap<ToolDocument, ToolDocumentDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => ParsePayload(s.Payload)));
    }

    private static JsonElement ParsePayload(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        return document.RootElement.Clone();
    }
}
