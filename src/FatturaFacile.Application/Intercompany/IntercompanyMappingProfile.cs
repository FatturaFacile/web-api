// <copyright file="IntercompanyMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The mappings of the module.
/// </summary>
public sealed class IntercompanyMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyMappingProfile"/> class.
    /// </summary>
    public IntercompanyMappingProfile()
    {
        _ = CreateMap<IntercompanyGroupSettings, IntercompanySettingsDto>()
            .ForMember(d => d.AmountTolerance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.AmountTolerance)));
        _ = CreateMap<IntercompanyPartyLink, IntercompanyPartyLinkDto>()
            .ForMember(d => d.EntityName, o => o.Ignore())
            .ForMember(d => d.CounterpartyName, o => o.Ignore());
        _ = CreateMap<IntercompanyPeriodRate, IntercompanyPeriodRateDto>()
            .ForMember(d => d.Rate, o => o.MapFrom(s => IntercompanyNumbers.Rate(s.Rate)));
        _ = CreateMap<IntercompanySyncEvent, IntercompanySyncEventDto>()
            .ForMember(d => d.Context, o => o.MapFrom(s => Parse(s.Context)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => s.Amount == null ? null : IntercompanyNumbers.Amount(s.Amount.Value)));
        _ = CreateMap<IntercompanyTransactionLink, IntercompanyTransactionDto>()
            .ForMember(d => d.SourceTenantName, o => o.Ignore())
            .ForMember(d => d.MirrorTenantName, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.NetAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.NetAmount)))
            .ForMember(d => d.TaxAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.TaxAmount)))
            .ForMember(d => d.GrossAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.GrossAmount)))
            .ForMember(d => d.SyncedPaidAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.SyncedPaidAmount)))
            .ForMember(d => d.PaidVariance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.PaidVariance)));
        _ = CreateMap<IntercompanyNettingItem, IntercompanyNettingItemDto>()
            .ForMember(d => d.OpenAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.OpenAmount)))
            .ForMember(d => d.AppliedAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.AppliedAmount)))
            .ForMember(d => d.FxRate, o => o.MapFrom(s => IntercompanyNumbers.Rate(s.FxRate)))
            .ForMember(d => d.Variance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.Variance)));
        _ = CreateMap<IntercompanyNettingRun, IntercompanyNettingRunDto>()
            .ForMember(d => d.Items, o => o.Ignore())
            .ForMember(d => d.ReceivableTotal, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.ReceivableTotal)))
            .ForMember(d => d.PayableTotal, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.PayableTotal)))
            .ForMember(d => d.NetAmount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.NetAmount)))
            .ForMember(d => d.FxVariance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.FxVariance)))
            .ForMember(d => d.AmountVariance, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.AmountVariance)));
        _ = CreateMap<IntercompanyReconciliationBatch, IntercompanyReconciliationBatchDto>()
            .ForMember(d => d.Totals, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<IntercompanyReconciliationItem, IntercompanyReconciliationItemDto>()
            .ForMember(d => d.EntityAName, o => o.Ignore())
            .ForMember(d => d.EntityBName, o => o.Ignore())
            .ForMember(d => d.AAmount, o => o.MapFrom(s => s.AAmount == null ? null : IntercompanyNumbers.Amount(s.AAmount.Value)))
            .ForMember(d => d.ATax, o => o.MapFrom(s => s.ATax == null ? null : IntercompanyNumbers.Amount(s.ATax.Value)))
            .ForMember(d => d.BAmount, o => o.MapFrom(s => s.BAmount == null ? null : IntercompanyNumbers.Amount(s.BAmount.Value)))
            .ForMember(d => d.BTax, o => o.MapFrom(s => s.BTax == null ? null : IntercompanyNumbers.Amount(s.BTax.Value)))
            .ForMember(d => d.Difference, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.Difference)))
            .ForMember(d => d.DifferenceGroupCurrency, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.DifferenceGroupCurrency)))
            .ForMember(d => d.AdjustmentAmount, o => o.MapFrom(s => s.AdjustmentAmount == null ? null : IntercompanyNumbers.Amount(s.AdjustmentAmount.Value)));
        _ = CreateMap<IntercompanyConsolidationPackage, IntercompanyPackageDto>()
            .ForMember(d => d.GeneratedAt, o => o.MapFrom(s => LedgerDateFormat.Instant(s.GeneratedAt)))
            .ForMember(d => d.Sections, o => o.Ignore())
            .ForMember(d => d.Payload, o => o.Ignore());
        _ = CreateMap<IntercompanyRunWorkflowEvent, IntercompanyWorkflowEventDto>();
        _ = CreateMap<IntercompanyManualLine, IntercompanyManualLineDto>()
            .ForMember(d => d.Debit, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.Debit)))
            .ForMember(d => d.Credit, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.Credit)));
        _ = CreateMap<IntercompanyManualAdjustment, IntercompanyManualAdjustmentDto>()
            .ForMember(d => d.Amount, o => o.MapFrom(s => IntercompanyNumbers.Amount(s.Amount)))
            .ForMember(d => d.Lines, o => o.MapFrom(s => IntercompanyEliminationJournal.ReadLines(s.Lines)));
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
