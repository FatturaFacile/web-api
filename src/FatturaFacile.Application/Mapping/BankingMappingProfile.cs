// <copyright file="BankingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper maps of the banking module: the statements, their lines and the reconciliation rules.
/// </summary>
public sealed class BankingMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BankingMappingProfile"/> class.
    /// </summary>
    public BankingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<BankStatementLine, BankStatementLineDto>();
        _ = CreateMap<BankStatement, BankStatementDto>()
            .ForCtorParam(nameof(BankStatementDto.ReconciledEntries), options => options.MapFrom(_ => (int?)null))
            .ForCtorParam(nameof(BankStatementDto.Lines), options => options.MapFrom(_ => (IReadOnlyList<BankStatementLineDto>?)null));
        _ = CreateMap<BankReconciliationRule, BankReconciliationRuleDto>();
    }
}
