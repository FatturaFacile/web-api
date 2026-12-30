// <copyright file="CorporateGroupMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the corporate group entities to their DTOs.</summary>
public sealed class CorporateGroupMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CorporateGroupMappingProfile"/> class.</summary>
    public CorporateGroupMappingProfile()
    {
        _ = CreateMap<CompanySite, CompanySiteDto>();
        _ = CreateMap<CompanyMember, CompanyMemberDto>();
        _ = CreateMap<CompanyAccountingSetting, CompanyAccountingSettingDto>();
        _ = CreateMap<Company, CompanyDetailDto>()
            .IncludeBase<Company, CompanyDto>()
            .ForMember(d => d.Sites, o => o.Ignore())
            .ForMember(d => d.AccountingSettings, o => o.Ignore());
        _ = CreateMap<CorporateIntercompanyTransaction, IntercompanyTransactionDto>();
        _ = CreateMap<CorporateIntercompanyTransaction, IntercompanyTransactionDetailDto>()
            .IncludeBase<CorporateIntercompanyTransaction, IntercompanyTransactionDto>()
            .ForMember(d => d.Seller, o => o.Ignore())
            .ForMember(d => d.Buyer, o => o.Ignore())
            .ForMember(d => d.Documents, o => o.Ignore());
        _ = CreateMap<CorporateIntercompanyDocument, IntercompanyDocumentDto>();
        _ = CreateMap<CorporateIntercompanyDocumentLine, IntercompanyDocumentLineDto>();
        _ = CreateMap<Company, IntercompanyCompanyDto>();
        _ = CreateMap<CorporateConsolidationRun, ConsolidationRunDto>()
            .ForMember(d => d.Summary, o => o.MapFrom(s => new ConsolidationSummaryDto
            {
                IncomeStatement = new ConsolidationIncomeStatementDto
                {
                    TotalRevenue = s.TotalRevenue,
                    TotalExpenses = s.TotalExpenses,
                    NetIncome = s.TotalRevenue - s.TotalExpenses,
                },
                BalanceSheet = new ConsolidationBalanceSheetDto
                {
                    TotalAssets = s.TotalAssets,
                    TotalLiabilities = s.TotalLiabilities,
                    TotalEquity = s.TotalEquity,
                    NetIncome = s.TotalRevenue - s.TotalExpenses,
                    IsBalanced = ConsolidationCalculator.IsBalanced(s),
                },
                EliminatedTransactions = s.EliminatedTransactions,
            }));
        _ = CreateMap<CorporateConsolidationRun, ConsolidationRunHeaderDto>();
        _ = CreateMap<CorporateConsolidationLine, ConsolidationAccountDto>()
            .ForMember(d => d.Companies, o => o.MapFrom((s, _) => s.CompanyBreakdown.ToDictionary(
                c => c.CompanyId.ToString(),
                c => new ConsolidationShareDto { Debit = c.Debit, Credit = c.Credit },
                StringComparer.Ordinal)));
        _ = CreateMap<CorporateConsolidationElimination, ConsolidationEliminationDto>()
            .ForMember(d => d.Type, o => o.MapFrom(s => s.EliminationType))
            .ForMember(d => d.TransactionId, o => o.MapFrom(s => s.IntercompanyTransactionId));
    }
}
