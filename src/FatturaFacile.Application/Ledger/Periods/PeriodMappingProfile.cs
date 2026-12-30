// <copyright file="PeriodMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The mappings of the accounting periods.
/// </summary>
public sealed class PeriodMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodMappingProfile"/> class.
    /// </summary>
    public PeriodMappingProfile()
    {
        _ = CreateMap<FiscalPeriod, AccountingPeriodDto>();
    }
}
