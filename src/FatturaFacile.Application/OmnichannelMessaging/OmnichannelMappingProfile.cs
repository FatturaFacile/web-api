// <copyright file="OmnichannelMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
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
        _ = CreateMap<OmniConversationThread, OmniThreadDto>()
            .ForMember(d => d.ContactName, o => o.Ignore())
            .ForMember(d => d.LinkedEntityLabel, o => o.Ignore())
            .ForMember(d => d.AssignedUserName, o => o.Ignore())
            .ForMember(d => d.LastMessagePreview, o => o.Ignore())
            .ForMember(d => d.LastMessageStatus, o => o.Ignore());
        _ = CreateMap<OmniMessage, OmniMessageDto>()
            .ForMember(d => d.MessageBody, o => o.MapFrom(s => s.Body))
            .ForMember(d => d.HasAttachment, o => o.MapFrom(s => s.AttachmentStoragePath != null))
            .ForMember(d => d.InteractivePayload, o => o.MapFrom((s, _) => Payload(s.InteractivePayloadJson)));
        _ = CreateMap<OmniContactConsent, OmniConsentDto>();
    }

    private static JsonElement? Payload(string? json) => json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);
}
