// <copyright file="MasterDataMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;

namespace FatturaFacile.Application.MasterData;

/// <summary>Maps the master data entities to their contracts.</summary>
public sealed class MasterDataMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MasterDataMappingProfile"/> class.</summary>
    public MasterDataMappingProfile()
    {
        _ = CreateMap<Contact, PartnerSummaryDto>();

        _ = CreateMap<DuplicateCandidate, DuplicateCandidateDto>()
            .ForCtorParam(nameof(DuplicateCandidateDto.ExistingPartner), o => o.MapFrom(_ => (PartnerSummaryDto?)null))
            .ForCtorParam(nameof(DuplicateCandidateDto.OtherPartner), o => o.MapFrom(_ => (PartnerSummaryDto?)null))
            .ForCtorParam(nameof(DuplicateCandidateDto.IncomingPartnerPayload), o => o.MapFrom(s => Payload(s)))
            .ForCtorParam(nameof(DuplicateCandidateDto.SimilarityScorePercentage), o => o.MapFrom(s => s.SimilarityScore))
            .ForCtorParam(nameof(DuplicateCandidateDto.MatchReasons), o => o.MapFrom(s => Reasons(s)));

        _ = CreateMap<PartnerMergeAudit, MergeAuditDto>()
            .ForCtorParam(nameof(MergeAuditDto.SurvivorPartner), o => o.MapFrom(_ => (PartnerSummaryDto?)null))
            .ForCtorParam(nameof(MergeAuditDto.AbsorbedPartner), o => o.MapFrom(_ => (PartnerSummaryDto?)null))
            .ForCtorParam(nameof(MergeAuditDto.AbsorbedPartnerSnapshot), o => o.MapFrom(s => Snapshot(s)))
            .ForCtorParam(nameof(MergeAuditDto.FieldResolutionMap), o => o.MapFrom(s => Resolutions(s)))
            .ForCtorParam(nameof(MergeAuditDto.ReassignedInvoicesCount), o => o.MapFrom(s => s.ReassignedInvoices))
            .ForCtorParam(nameof(MergeAuditDto.ReassignedOrdersCount), o => o.MapFrom(s => s.ReassignedOrders))
            .ForCtorParam(nameof(MergeAuditDto.ReassignedLedgerEntriesCount), o => o.MapFrom(s => s.ReassignedLedgerEntries))
            .ForCtorParam(nameof(MergeAuditDto.ReassignedRelationsSummary), o => o.MapFrom(s => Summary(s)));
    }

    private static IReadOnlyDictionary<string, string?> Payload(DuplicateCandidate candidate) =>
        MdmJson.Read<Dictionary<string, string?>>(candidate.IncomingPayload);

    private static IReadOnlyList<string> Reasons(DuplicateCandidate candidate) => MdmJson.Read<string[]>(candidate.MatchReasons);

    private static IReadOnlyDictionary<string, string?> Snapshot(PartnerMergeAudit audit) =>
        MdmJson.Read<Dictionary<string, string?>>(audit.Snapshot);

    private static IReadOnlyDictionary<string, FieldResolutionDto> Resolutions(PartnerMergeAudit audit) =>
        MdmJson.Read<Dictionary<string, FieldResolutionDto>>(audit.FieldResolutionMap);

    private static RelationsSummaryDto Summary(PartnerMergeAudit audit) => MdmJson.Read<RelationsSummaryDto>(audit.RelationsSummary);
}
