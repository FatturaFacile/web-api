// <copyright file="GovernanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>Maps the governance records; names, ratings and lateness are added by the presenters.</summary>
public sealed class GovernanceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="GovernanceMappingProfile"/> class.</summary>
    public GovernanceMappingProfile()
    {
        _ = CreateMap<GovRisk, GovRiskDto>()
            .ForMember(d => d.InherentRating, o => o.MapFrom((s, _) => GovRiskRating.Of(s.InherentScore)))
            .ForMember(d => d.ResidualRating, o => o.MapFrom((s, _) => s.ResidualScore is { } score ? GovRiskRating.Of(score) : null))
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.IsReviewOverdue, o => o.Ignore())
            .ForMember(d => d.Controls, o => o.Ignore());
        _ = CreateMap<GovControl, GovControlDto>()
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.IsTestOverdue, o => o.Ignore())
            .ForMember(d => d.RiskIds, o => o.Ignore());
        _ = CreateMap<GovAuditPlan, GovAuditPlanDto>()
            .ForMember(d => d.ApprovedBy, o => o.Ignore())
            .ForMember(d => d.AuditsCount, o => o.Ignore())
            .ForMember(d => d.Audits, o => o.Ignore());
        _ = CreateMap<GovAudit, GovAuditDto>()
            .ForMember(d => d.LeadAuditor, o => o.Ignore())
            .ForMember(d => d.FindingsCount, o => o.Ignore())
            .ForMember(d => d.IsLateToStart, o => o.Ignore())
            .ForMember(d => d.TeamMemberIds, o => o.MapFrom((s, _) => (IReadOnlyList<Guid>)[.. s.TeamMemberIds]));
        _ = CreateMap<GovFinding, GovFindingDto>()
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.AcceptedBy, o => o.Ignore())
            .ForMember(d => d.ClosedBy, o => o.Ignore())
            .ForMember(d => d.ActionsCount, o => o.Ignore())
            .ForMember(d => d.Actions, o => o.Ignore());
        _ = CreateMap<GovAction, GovActionDto>()
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.CompletedBy, o => o.Ignore())
            .ForMember(d => d.VerifiedBy, o => o.Ignore())
            .ForMember(d => d.Finding, o => o.Ignore());
        _ = CreateMap<GovObligation, GovObligationDto>()
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.LastCompletedBy, o => o.Ignore())
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.IsDueSoon, o => o.Ignore());
        _ = CreateMap<GovSodRule, GovSodRuleDto>()
            .ForMember(d => d.DutiesA, o => o.MapFrom((s, _) => (IReadOnlyList<string>)[.. s.DutiesA]))
            .ForMember(d => d.DutiesB, o => o.MapFrom((s, _) => (IReadOnlyList<string>)[.. s.DutiesB]));
        _ = CreateMap<GovSodViolation, GovSodViolationDto>()
            .ForMember(d => d.RuleCode, o => o.Ignore())
            .ForMember(d => d.RuleTitle, o => o.Ignore())
            .ForMember(d => d.Severity, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore());
        _ = CreateMap<GovSodWaiver, GovSodExceptionDto>()
            .ForMember(d => d.RuleCode, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Approver, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore());
        _ = CreateMap<GovControlTestRun, GovControlTestDto>()
            .ForMember(d => d.Tester, o => o.Ignore())
            .ForMember(d => d.EvidenceDocumentIds, o => o.MapFrom((s, _) => (IReadOnlyList<Guid>)[.. s.EvidenceDocumentIds]));
    }
}
