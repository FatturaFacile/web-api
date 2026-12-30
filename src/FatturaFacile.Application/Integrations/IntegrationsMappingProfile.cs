// <copyright file="IntegrationsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Portal;

namespace FatturaFacile.Application.Integrations;

/// <summary>Maps the API keys and the webhooks. Tokens and secrets are never mapped.</summary>
public sealed class IntegrationsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="IntegrationsMappingProfile"/> class.</summary>
    public IntegrationsMappingProfile()
    {
        _ = CreateMap<PortalPaymentLink, PaymentLinkDto>();
        _ = CreateMap<ApiKey, ApiKeyDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.RevokedAt == null ? ApiKeyStatuses.Active : ApiKeyStatuses.Revoked));
        _ = CreateMap<ApiKey, IssuedApiKeyDto>()
            .IncludeBase<ApiKey, ApiKeyDto>()
            .ForMember(d => d.Token, o => o.Ignore())
            .ForMember(d => d.Replaces, o => o.Ignore());
        _ = CreateMap<WebhookEndpoint, WebhookEndpointDto>()
            .ForMember(d => d.Secret, o => o.Ignore());
        _ = CreateMap<WebhookDelivery, WebhookDeliveryDto>()
            .ForMember(d => d.Payload, o => o.Ignore())
            .ForMember(d => d.AttemptLog, o => o.Ignore());
        _ = CreateMap<WebhookDeliveryAttempt, WebhookAttemptDto>();
    }
}
