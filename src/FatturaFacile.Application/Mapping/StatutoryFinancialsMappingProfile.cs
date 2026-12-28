// <copyright file="StatutoryFinancialsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the statutory dossiers to their DTOs.</summary>
public sealed class StatutoryFinancialsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="StatutoryFinancialsMappingProfile"/> class.</summary>
    public StatutoryFinancialsMappingProfile()
    {
        _ = CreateMap<FiscalYear, FiscalYearRefDto>();
        _ = CreateMap<StatutoryArtifact, StatutoryArtifactDto>()
            .ForMember(d => d.Verification, o => o.MapFrom((s, _) => StatutoryJson.Read<ArtifactVerificationDto>(s.VerificationJson)));
        _ = CreateMap<StatutoryDossier, DossierSummaryDto>()
            .ForMember(d => d.FiscalYear, o => o.Ignore())
            .ForMember(d => d.RoundingToUnitMode, o => o.MapFrom(s => s.RoundingMode))
            .ForMember(d => d.HasStatements, o => o.MapFrom(s => s.BalanceSheetJson != null))
            .ForMember(d => d.NetResult, o => o.MapFrom((s, _) => s.NetResult?.ToString("0.0000", CultureInfo.InvariantCulture)));
    }
}
