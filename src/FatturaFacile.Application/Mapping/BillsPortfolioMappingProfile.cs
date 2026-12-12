// <copyright file="BillsPortfolioMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Protests;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// The maps of the bills and checks portfolio.
/// </summary>
public sealed class BillsPortfolioMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BillsPortfolioMappingProfile"/> class.
    /// </summary>
    public BillsPortfolioMappingProfile()
    {
        _ = CreateMap<PortfolioEffect, EffectDto>()
            .ForMember(d => d.AllowedTransitions, o => o.MapFrom(s => EffectStatuses.AllowedFrom(s.Status, s.Direction)))
            .ForMember(d => d.Customer, o => o.Ignore())
            .ForMember(d => d.Supplier, o => o.Ignore())
            .ForMember(d => d.EndorsedTo, o => o.Ignore())
            .ForMember(d => d.Allocations, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.Attachments, o => o.Ignore())
            .ForMember(d => d.AttachmentsCount, o => o.Ignore())
            .ForMember(d => d.Dossiers, o => o.Ignore())
            .ForMember(d => d.Renewals, o => o.Ignore());
        _ = CreateMap<PortfolioEffect, EffectRenewalDto>();
        _ = CreateMap<PortfolioEffect, DossierEffectDto>();
        _ = CreateMap<PortfolioEffectAttachment, AttachmentDto>()
            .ForMember(d => d.EffectId, o => o.MapFrom(s => s.PortfolioEffectId));
        _ = CreateMap<ProtestDossier, DossierDto>()
            .ForMember(d => d.Effect, o => o.Ignore())
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.ReopenedInstallmentIds, o => o.MapFrom(s => PortfolioCases.ReopenedOf(s)));
        _ = CreateMap<EffectAllocation, AllocationDto>()
            .ForMember(d => d.Covered, o => o.MapFrom(s => s.ReversedAt == null));
        _ = CreateMap<EffectLifecycleEvent, EffectEventDto>()
            .ForMember(d => d.Financials, o => o.MapFrom(s => Parse(s.Financials)));
        _ = CreateMap<PortfolioStampRule, StampRuleDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
    }

    private static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
