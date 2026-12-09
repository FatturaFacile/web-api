// <copyright file="AiCognitiveMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AiCognitive.Audit;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps the AI cognitive entities to their DTOs. The JSON columns are stored as text and read back as JSON values; the secrets of a
/// provider are never mapped (the presenter adds what is safe to show).
/// </summary>
public sealed class AiCognitiveMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AiCognitiveMappingProfile"/> class.
    /// </summary>
    public AiCognitiveMappingProfile()
    {
        _ = CreateMap<CognitiveSuggestion, SuggestionDto>()
            .ForCtorParam(nameof(SuggestionDto.ProposedPayload), options => options.MapFrom(s => AiJson.ObjectOrEmpty(s.ProposedPayloadJson)))
            .ForCtorParam(nameof(SuggestionDto.FieldConfidences), options => options.MapFrom(s => AiJson.ObjectOrEmpty(s.FieldConfidencesJson)))
            .ForCtorParam(nameof(SuggestionDto.Citations), options => options.MapFrom(s => AiJson.ArrayOrEmpty(s.CitationsJson)))
            .ForCtorParam(nameof(SuggestionDto.FinalPayload), options => options.MapFrom(s => AiJson.ObjectOrNull(s.FinalPayloadJson)));
        _ = CreateMap<AiProviderConfig, AiProviderDto>()
            .ForCtorParam(nameof(AiProviderDto.IsLocal), options => options.MapFrom(s => AiProviders.IsLocal(s.Provider)))
            .ForCtorParam(nameof(AiProviderDto.HasApiKey), options => options.MapFrom(_ => false))
            .ForCtorParam(nameof(AiProviderDto.Extra), options => options.MapFrom(_ => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)));
        _ = CreateMap<AiAutomationRule, AutomationRuleDto>();
        _ = CreateMap<AutomationSettings, AutomationRuleSettingDto>()
            .ForCtorParam(nameof(AutomationRuleSettingDto.IsEnabled), options => options.MapFrom(s => s.Enabled))
            .ForCtorParam(nameof(AutomationRuleSettingDto.AutoApproveEnabled), options => options.MapFrom(s => s.AutoApprove))
            .ForCtorParam(nameof(AutomationRuleSettingDto.AutoApproveMinConfidence), options => options.MapFrom(s => s.MinConfidence))
            .ForCtorParam(nameof(AutomationRuleSettingDto.MaxAutoAmount), options => options.MapFrom(s => s.MaxAmount))
            .ForCtorParam(nameof(AutomationRuleSettingDto.DataClassification), options => options.MapFrom(s => s.Classification));
        _ = CreateMap<AiAuditTrail, AuditEntryDto>()
            .ForCtorParam(nameof(AuditEntryDto.Payload), options => options.MapFrom(s => AiJson.ObjectOrNull(s.PayloadJson)));
    }
}
