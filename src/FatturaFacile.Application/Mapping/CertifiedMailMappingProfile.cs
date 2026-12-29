// <copyright file="CertifiedMailMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Mapping of the certified mail entities to their views. Related names and labels are filled by the views service.
/// </summary>
public sealed class CertifiedMailMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CertifiedMailMappingProfile"/> class.
    /// </summary>
    public CertifiedMailMappingProfile()
    {
        _ = CreateMap<CertifiedMailAccount, AccountDto>()
            .ForMember(d => d.HasPassword, o => o.MapFrom(s => s.PasswordProtected != null))
            .ForMember(d => d.HasApiKey, o => o.MapFrom(s => s.ApiKeyProtected != null))
            .ForMember(d => d.ComplianceFlags, o => o.MapFrom(s => new ComplianceFlagsDto
            {
                Zertes = s.ComplianceZertes,
                OelLp = s.ComplianceOelLp,
                Schkg = s.ComplianceSchkg,
                Lp = s.ComplianceLp,
            }));
        _ = CreateMap<LegalDeadline, DeadlineDto>()
            .ForMember(d => d.MessageSubject, o => o.Ignore())
            .ForMember(d => d.DaysRemaining, o => o.Ignore());
        _ = CreateMap<CertifiedMessage, MessageDto>()
            .ForMember(d => d.AccountName, o => o.Ignore())
            .ForMember(d => d.ToAddresses, o => o.Ignore())
            .ForMember(d => d.AssignedUser, o => o.Ignore())
            .ForMember(d => d.LinkedEntity, o => o.Ignore())
            .ForMember(d => d.IsEscalated, o => o.MapFrom(s => s.EscalationLevel > 0 && s.AcknowledgedAt == null))
            .ForMember(d => d.HasAttachments, o => o.Ignore());
        _ = CreateMap<CertifiedMessage, MessageDetailDto>()
            .IncludeBase<CertifiedMessage, MessageDto>()
            .ForMember(d => d.Headers, o => o.Ignore())
            .ForMember(d => d.Daticert, o => o.Ignore())
            .ForMember(d => d.Signature, o => o.Ignore())
            .ForMember(d => d.Hashes, o => o.Ignore())
            .ForMember(d => d.Receipts, o => o.Ignore())
            .ForMember(d => d.Deadlines, o => o.Ignore())
            .ForMember(d => d.Attachments, o => o.Ignore())
            .ForMember(d => d.Preservation, o => o.Ignore())
            .ForMember(d => d.Timeline, o => o.Ignore());
        _ = CreateMap<CertifiedReceipt, ReceiptDto>();
        _ = CreateMap<CertifiedMessageAttachment, AttachmentDto>()
            .ForMember(d => d.ExtractedTextPreview, o => o.Ignore());
    }
}
