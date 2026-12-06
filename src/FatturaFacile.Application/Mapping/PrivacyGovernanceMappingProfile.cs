// <copyright file="PrivacyGovernanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the privacy governance features ("/api/v1/privacy"). The deadline figures of a request depend on
/// the current instant, so <see cref="DsarRequestAssembler"/> fills them and the entity mapping leaves them empty.
/// </summary>
public sealed class PrivacyGovernanceMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PrivacyGovernanceMappingProfile"/> class.
    /// </summary>
    public PrivacyGovernanceMappingProfile()
    {
        _ = CreateMap<DataBreachIncident, DataBreachIncidentDto>();
        _ = CreateMap<ConsentLedgerEntry, ConsentLedgerEntryDto>();
        _ = CreateMap<DsarRequest, DsarRequestDto>()
            .ForCtorParam(nameof(DsarRequestDto.DaysRemaining), options => options.MapFrom(_ => (int?)null))
            .ForCtorParam(nameof(DsarRequestDto.IsOverdue), options => options.MapFrom(_ => false));
        _ = CreateMap<DataRetentionRule, DataRetentionRuleDto>();
        _ = CreateMap<RetentionRunLog, RetentionRunLogDto>();
        _ = CreateMap<RopaRecord, RopaRecordDto>();
    }
}
