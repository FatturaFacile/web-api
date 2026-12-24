// <copyright file="EsterometroMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of the self-invoices (esterometro).</summary>
public sealed class EsterometroMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="EsterometroMappingProfile"/> class.</summary>
    public EsterometroMappingProfile()
    {
        _ = CreateMap<SelfInvoiceClassificationRule, SelfInvoiceRuleDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<SelfInvoiceSetting, SelfInvoiceSettingDto>();
        _ = CreateMap<SelfInvoiceLine, SelfInvoiceLineDto>();
        _ = CreateMap<SelfInvoiceSdiLog, SelfInvoiceSdiLogDto>();
        _ = CreateMap<SelfInvoice, SelfInvoiceDto>()
            .ForMember(d => d.DocumentTypeLabel, o => o.Ignore())
            .ForMember(d => d.LegalReference, o => o.Ignore())
            .ForMember(d => d.ComplianceWarnings, o => o.Ignore())
            .ForMember(d => d.DeadlineUrgency, o => o.Ignore())
            .ForMember(d => d.SupplierAddress, o => o.Ignore())
            .ForMember(d => d.XmlContent, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.SdiLogs, o => o.Ignore());
    }
}
