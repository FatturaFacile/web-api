// <copyright file="CollaborationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Collaboration;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The maps of the collaboration rows.</summary>
public sealed class CollaborationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CollaborationMappingProfile"/> class.</summary>
    public CollaborationMappingProfile()
    {
        _ = CreateMap<CollabTag, CollabTagDto>()
            .ForMember(d => d.UsageCount, o => o.Ignore());
        _ = CreateMap<CollabComment, CollabCommentDto>()
            .ForMember(d => d.RecordType, o => o.MapFrom(s => s.CommentableType))
            .ForMember(d => d.RecordId, o => o.MapFrom(s => s.CommentableId))
            .ForMember(d => d.Mentions, o => o.MapFrom((s, _) => (IReadOnlyList<Guid>)[.. s.MentionedUserIds]))
            .ForMember(d => d.Author, o => o.Ignore())
            .ForMember(d => d.CanEdit, o => o.Ignore())
            .ForMember(d => d.CanDelete, o => o.Ignore());
    }
}
