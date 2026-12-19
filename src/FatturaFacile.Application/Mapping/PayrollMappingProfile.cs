// <copyright file="PayrollMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.HumanResources;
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
        _ = CreateMap<PayrollTimeInput, PayrollInputDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => PayrollFigures.Fixed(s.Quantity, 4)))
            .ForMember(d => d.Rate, o => o.MapFrom(s => PayrollFigures.Fixed(s.Rate, 4)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => FrontierDecimals.Money(s.Amount)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollLegalParameter, PayrollLegalParameterDto>()
            .ForMember(d => d.Parameters, o => o.MapFrom(s => PayrollAnnualParameterJson.Read(s.Parameters)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollPayslipLine, PayrollPayslipLineDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => PayrollFigures.Fixed(s.Quantity, 4)))
            .ForMember(d => d.Rate, o => o.MapFrom(s => PayrollFigures.Fixed(s.Rate, 4)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => FrontierDecimals.Money(s.Amount)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollPayslip, PayrollPayslipDto>()
            .ForMember(d => d.PaidDays, o => o.MapFrom(s => FrontierDecimals.Money(s.PaidDays)))
            .ForMember(d => d.Currency, o => o.Ignore())
            .ForMember(d => d.GrossSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.GrossSalary)))
            .ForMember(d => d.AhvBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.AhvBasis)))
            .ForMember(d => d.AlvBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.AlvBasis)))
            .ForMember(d => d.UvgBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.UvgBasis)))
            .ForMember(d => d.KtgBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.KtgBasis)))
            .ForMember(d => d.BvgInsuredSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.BvgInsuredSalary)))
            .ForMember(d => d.WithholdingTaxBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.WithholdingTaxBasis)))
            .ForMember(d => d.WithholdingTaxRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.WithholdingTaxRatePercent, 4)))
            .ForMember(d => d.EmployeeDeductions, o => o.MapFrom(s => FrontierDecimals.Money(s.EmployeeDeductions)))
            .ForMember(d => d.NetSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.NetSalary)))
            .ForMember(d => d.PayoutAmount, o => o.MapFrom(s => FrontierDecimals.Money(s.PayoutAmount)))
            .ForMember(d => d.EmployerContributions, o => o.MapFrom(s => FrontierDecimals.Money(s.EmployerContributions)))
            .ForMember(d => d.Warnings, o => o.MapFrom(s => PayrollPayslipWarnings.Read(s.Warnings)))
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollRunRecord, PayrollRunDto>()
            .ForMember(d => d.PaymentDate, o => o.MapFrom(s => s.PaymentDate == null ? null : s.PaymentDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)))
            .ForMember(d => d.EmployeesCount, o => o.Ignore())
            .ForMember(d => d.TotalGross, o => o.Ignore())
            .ForMember(d => d.TotalNet, o => o.Ignore())
            .ForMember(d => d.Payslips, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollRunEvent, PayrollRunEventDto>()
            .ForMember(d => d.Totals, o => o.MapFrom(s => PayrollRunTotals.Read(s.Totals)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollPayslip, PayrollSimulatedPayslipDto>()
            .ForMember(d => d.PaidDays, o => o.MapFrom(s => FrontierDecimals.Money(s.PaidDays)))
            .ForMember(d => d.GrossSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.GrossSalary)))
            .ForMember(d => d.AhvBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.AhvBasis)))
            .ForMember(d => d.AlvBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.AlvBasis)))
            .ForMember(d => d.UvgBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.UvgBasis)))
            .ForMember(d => d.KtgBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.KtgBasis)))
            .ForMember(d => d.BvgInsuredSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.BvgInsuredSalary)))
            .ForMember(d => d.WithholdingTaxBasis, o => o.MapFrom(s => FrontierDecimals.Money(s.WithholdingTaxBasis)))
            .ForMember(d => d.WithholdingTaxRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.WithholdingTaxRatePercent, 4)))
            .ForMember(d => d.EmployeeDeductions, o => o.MapFrom(s => FrontierDecimals.Money(s.EmployeeDeductions)))
            .ForMember(d => d.NetSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.NetSalary)))
            .ForMember(d => d.PayoutAmount, o => o.MapFrom(s => FrontierDecimals.Money(s.PayoutAmount)))
            .ForMember(d => d.EmployerContributions, o => o.MapFrom(s => FrontierDecimals.Money(s.EmployerContributions)))
            .ForMember(d => d.Warnings, o => o.MapFrom(s => PayrollPayslipWarnings.Read(s.Warnings)))
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<PayrollPayslipLine, PayrollSimulatedLineDto>()
            .ForMember(d => d.Quantity, o => o.MapFrom(s => PayrollFigures.Fixed(s.Quantity, 4)))
            .ForMember(d => d.Rate, o => o.MapFrom(s => PayrollFigures.Fixed(s.Rate, 4)))
            .ForMember(d => d.Amount, o => o.MapFrom(s => FrontierDecimals.Money(s.Amount)));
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
