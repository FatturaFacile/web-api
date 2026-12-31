// <copyright file="OutboxMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Application.Outbox.DeadLetters;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>The mappings of the event platform.</summary>
public sealed class OutboxMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="OutboxMappingProfile"/> class.</summary>
    public OutboxMappingProfile()
    {
        _ = CreateMap<OutboxMessage, DeadLetterDto>()
            .ForMember(d => d.Status, o => o.MapFrom(m => m.Status.ToString()))
            .ForMember(d => d.StatusLabel, o => o.Ignore());
        _ = CreateMap<EventSchema, EventSchemaSummaryDto>()
            .ForCtorParam(nameof(EventSchemaSummaryDto.Title), o => o.MapFrom(s => Annotation(s.SchemaJson, "title")))
            .ForCtorParam(nameof(EventSchemaSummaryDto.Description), o => o.MapFrom(s => Annotation(s.SchemaJson, "description")));
        _ = CreateMap<EventSchema, EventSchemaDto>()
            .ForCtorParam(nameof(EventSchemaDto.Schema), o => o.MapFrom(s => Parse(s.SchemaJson)));
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static string? Annotation(string json, string name)
    {
        var root = Parse(json);
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }
}
