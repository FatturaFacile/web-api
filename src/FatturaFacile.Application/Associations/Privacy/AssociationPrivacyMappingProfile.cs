// <copyright file="AssociationPrivacyMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.NonProfit;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Maps the data protection records and the household of a person.</summary>
public sealed class AssociationPrivacyMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AssociationPrivacyMappingProfile"/> class.</summary>
    public AssociationPrivacyMappingProfile()
    {
        _ = CreateMap<AssociationProcessingActivity, ProcessingActivityDto>();

        // The proof is stored protected; the handlers reveal it after mapping.
        _ = CreateMap<AssociationConsent, ConsentDto>()
            .ForMember(d => d.Proof, o => o.Ignore());
        _ = CreateMap<AssociationMember, MemberHouseholdDto>();
    }
}
