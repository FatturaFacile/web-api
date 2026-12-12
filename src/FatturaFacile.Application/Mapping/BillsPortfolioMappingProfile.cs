// <copyright file="BillsPortfolioMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Application.BillsPortfolio.Protests;
using FatturaFacile.Domain.Banking;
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
        _ = CreateMap<BillDiscountList, DiscountListDto>()
            .ForMember(d => d.CompanyBankAccountId, o => o.MapFrom(s => s.BankAccountId))
            .ForMember(d => d.Bank, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<BillDiscountListItem, DiscountListItemDto>()
            .ForMember(d => d.EffectId, o => o.MapFrom(s => s.PortfolioEffectId))
            .ForMember(d => d.ProtocolNumber, o => o.Ignore())
            .ForMember(d => d.EffectNumber, o => o.Ignore())
            .ForMember(d => d.EffectType, o => o.Ignore())
            .ForMember(d => d.DraweeName, o => o.Ignore());
        _ = CreateMap<BankAccount, ListBankDto>();
        _ = CreateMap<BankAccount, CastellettoDto>()
            .ForMember(d => d.BankAccountId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.CeilingAmount, o => o.MapFrom(s => s.CastellettoCeiling))
            .ForMember(d => d.UsedAmount, o => o.Ignore())
            .ForMember(d => d.AvailableAmount, o => o.Ignore())
            .ForMember(d => d.UtilizationPercentage, o => o.Ignore())
            .ForMember(d => d.TrafficLight, o => o.Ignore());
        _ = CreateMap<PortfolioEffect, ListQuoteRowDto>()
            .ForMember(d => d.EffectId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.NominalAmount, o => o.MapFrom(s => s.Amount))
            .ForMember(d => d.ExposureAmount, o => o.Ignore())
            .ForMember(d => d.BankDays, o => o.Ignore())
            .ForMember(d => d.InterestAmount, o => o.Ignore())
            .ForMember(d => d.CommissionAmount, o => o.Ignore())
            .ForMember(d => d.NetAmount, o => o.Ignore());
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
