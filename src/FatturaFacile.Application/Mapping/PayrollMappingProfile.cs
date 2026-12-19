// <copyright file="PayrollMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the payroll module entities.</summary>
public sealed class PayrollMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PayrollMappingProfile"/> class.</summary>
    public PayrollMappingProfile()
    {
        _ = CreateMap<PayrollFrontierMunicipality, FrontierMunicipalityDto>()
            .ForMember(d => d.DistanceKm, o => o.MapFrom(s => s.DistanceKm == null ? (double?)null : (double)s.DistanceKm.Value))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollAbsence, PayrollAbsenceDto>()
            .ForMember(d => d.Percent, o => o.MapFrom(s => FrontierDecimals.Money(s.Percent)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollEmployeeChild, PayrollEmployeeChildDto>()
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollCollectiveAgreement, PayrollCollectiveAgreementDto>()
            .ForMember(d => d.WeeklyHours, o => o.MapFrom(s => FrontierDecimals.Money(s.WeeklyHours)))
            .ForMember(d => d.EmployerInpsRatePercent, o => o.MapFrom(s => s.EmployerInpsRatePercent == null ? null : FrontierDecimals.Money(s.EmployerInpsRatePercent.Value)))
            .ForMember(d => d.Levels, o => o.Ignore())
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollCollectiveAgreementLevel, PayrollCollectiveAgreementLevelDto>()
            .ForMember(d => d.MonthlyMinimum, o => o.MapFrom(s => FrontierDecimals.Money(s.MonthlyMinimum)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollAnnualParameter, PayrollAnnualParameterDto>()
            .ForMember(d => d.Parameters, o => o.MapFrom(s => PayrollAnnualParameterJson.Read(s.Parameters)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
    }
}
