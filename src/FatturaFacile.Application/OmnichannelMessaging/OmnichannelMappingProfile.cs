// <copyright file="OmnichannelMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The maps of the messaging rows.</summary>
public sealed class OmnichannelMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="OmnichannelMappingProfile"/> class.</summary>
    public OmnichannelMappingProfile()
    {
        _ = CreateMap<OmniMessagingAccount, OmniAccountDto>()
            .ForMember(d => d.HasCredentials, o => o.MapFrom(s => s.ProtectedCredentials != null))
            .ForMember(d => d.OptOutKeywords, o => o.MapFrom((s, _) => OmniAccounts.EffectiveKeywords(s.OptOutKeywords)))
            .ForMember(d => d.WebhookUrl, o => o.Ignore());
        _ = CreateMap<OmniMessageTemplate, OmniTemplateDto>()
            .ForMember(d => d.BodyPlaceholdersSchema, o => o.MapFrom((s, _) => OmniTemplateText.Read<OmniPlaceholder>(s.PlaceholdersJson)))
            .ForMember(d => d.InteractiveButtons, o => o.MapFrom((s, _) => OmniTemplateText.Read<OmniButton>(s.ButtonsJson)))
            .ForMember(d => d.ChannelType, o => o.Ignore());
    }
}
