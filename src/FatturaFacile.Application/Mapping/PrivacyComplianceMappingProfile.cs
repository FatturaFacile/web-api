// <copyright file="PrivacyComplianceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Privacy.Compliance.AccessLogs;
using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subprocessors;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the privacy compliance features. The values that depend on the current time (hours remaining, overdue
/// flags, deadlines in force) and the history of a request are filled by the assemblers, so the entity mappings leave them empty.
/// </summary>
public sealed class PrivacyComplianceMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PrivacyComplianceMappingProfile"/> class.
    /// </summary>
    public PrivacyComplianceMappingProfile()
    {
        _ = CreateMap<PrivacyDataBreach, PrivacyDataBreachDto>()
            .ForCtorParam(nameof(PrivacyDataBreachDto.HoursRemaining), options => options.MapFrom(_ => (double?)null))
            .ForCtorParam(nameof(PrivacyDataBreachDto.IsNotificationOverdue), options => options.MapFrom(_ => false));
        _ = CreateMap<PrivacyDsrEvent, PrivacyDsrEventDto>();
        _ = CreateMap<PrivacyDataSubjectRequest, PrivacyDataSubjectRequestDto>()
            .ForCtorParam(nameof(PrivacyDataSubjectRequestDto.EffectiveDeadlineAt), options => options.MapFrom(source => source.EffectiveDeadline))
            .ForCtorParam(nameof(PrivacyDataSubjectRequestDto.IsOverdue), options => options.MapFrom(_ => false))
            .ForCtorParam(nameof(PrivacyDataSubjectRequestDto.DaysRemaining), options => options.MapFrom(_ => (int?)null))
            .ForCtorParam(nameof(PrivacyDataSubjectRequestDto.Events), options => options.MapFrom(_ => (IReadOnlyList<PrivacyDsrEventDto>?)null));
        _ = CreateMap<PrivacyProcessingActivity, PrivacyProcessingActivityDto>();
        _ = CreateMap<PrivacySubprocessor, PrivacySubprocessorDto>();
        _ = CreateMap<PrivacyRetentionPolicy, PrivacyRetentionPolicyDto>();
        _ = CreateMap<PrivacyRetentionRun, PrivacyRetentionRunDto>();
        _ = CreateMap<PrivacySensitiveAccessLog, PrivacySensitiveAccessLogDto>();
    }
}
