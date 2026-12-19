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
        _ = CreateMap<PayrollFamilyAllowanceRate, PayrollFamilyAllowanceRateDto>()
            .ForMember(d => d.ChildAllowance, o => o.MapFrom(s => FrontierDecimals.Money(s.ChildAllowance)))
            .ForMember(d => d.EducationAllowance, o => o.MapFrom(s => FrontierDecimals.Money(s.EducationAllowance)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollConstructionParameter, PayrollConstructionParameterDto>()
            .ForMember(d => d.AnnualHours, o => o.MapFrom(s => FrontierDecimals.Money(s.AnnualHours)))
            .ForMember(d => d.MinimumWages, o => o.MapFrom(s => ConstructionMinimumWages.Read(s.MinimumWages)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollEmployeeProfile, PayrollEmployeeProfileDto>()
            .ForMember(d => d.IbanWarnings, o => o.MapFrom(s => PayrollProfileFigures.IbanWarnings(s.Iban)))
            .ForMember(d => d.HourlyWage, o => o.MapFrom(s => PayrollProfileFigures.Money(s.HourlyWage)))
            .ForMember(d => d.WeeklyHours, o => o.MapFrom(s => FrontierDecimals.Money(s.WeeklyHours)))
            .ForMember(d => d.WithholdingTaxRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.WithholdingTaxRatePercent)))
            .ForMember(d => d.NonOccupationalAccidentRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.NonOccupationalAccidentRatePercent)))
            .ForMember(d => d.OccupationalAccidentRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.OccupationalAccidentRatePercent)))
            .ForMember(d => d.DailySicknessRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.DailySicknessRatePercent)))
            .ForMember(d => d.FamilyAllowanceFundRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.FamilyAllowanceFundRatePercent)))
            .ForMember(d => d.PensionFundEmployeeRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.PensionFundEmployeeRatePercent)))
            .ForMember(d => d.RegionalSurchargeRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.RegionalSurchargeRatePercent)))
            .ForMember(d => d.MunicipalSurchargeRatePercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.MunicipalSurchargeRatePercent)))
            .ForMember(d => d.OtherEmploymentFtePercent, o => o.MapFrom(s => FrontierDecimals.Money(s.OtherEmploymentFtePercent)))
            .ForMember(d => d.QstRateDeterminingPercent, o => o.MapFrom(s => PayrollProfileFigures.Money(s.QstRateDeterminingPercent)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
    }
}
