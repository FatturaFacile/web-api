// <copyright file="CommunicationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>The communication mappings.</summary>
public sealed class CommunicationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CommunicationMappingProfile"/> class.</summary>
    public CommunicationMappingProfile()
    {
        _ = CreateMap<CommunicationTemplate, CommunicationTemplateDto>()
            .ForMember(d => d.Placeholders, o => o.MapFrom((s, _) => CommunicationText.Placeholders(s.Subject, s.Body)));
        _ = CreateMap<DeliveryLog, DeliveryLogDto>();
        _ = CreateMap<CommunicationCampaign, CampaignDto>();
        _ = CreateMap<CampaignRecipient, CampaignRecipientDto>();
        _ = CreateMap<CommunicationConversation, ConversationDto>().ForMember(d => d.Messages, o => o.Ignore());
        _ = CreateMap<ConversationMessage, ConversationMessageDto>();
    }
}
