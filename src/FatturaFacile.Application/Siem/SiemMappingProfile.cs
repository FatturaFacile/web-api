// <copyright file="SiemMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary>The SIEM mappings.</summary>
public sealed class SiemMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="SiemMappingProfile"/> class.</summary>
    public SiemMappingProfile()
    {
        _ = CreateMap<UserAccessLog, AccessLogDto>()
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Metadata, o => o.MapFrom(s => SiemJson.Parse(s.MetadataJson)))
            .ForMember(d => d.HashVerified, o => o.MapFrom(s => s.ComputeHash() == s.ImmutableHash));
        _ = CreateMap<PersonalDataAccessLog, JournalEntryDto>()
            .ForMember(d => d.Actor, o => o.Ignore())
            .ForMember(d => d.HashVerified, o => o.MapFrom(s => s.ComputeHash() == s.ImmutableHash));
        _ = CreateMap<TechnicalErrorLog, TechnicalErrorDto>()
            .ForMember(d => d.ContextSanitized, o => o.MapFrom(s => SiemJson.Parse(s.ContextJson)));
        _ = CreateMap<UserSession, SiemSessionDto>()
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.ExpiresAt, o => o.Ignore())
            .ForMember(d => d.IsCurrent, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore());
    }
}
