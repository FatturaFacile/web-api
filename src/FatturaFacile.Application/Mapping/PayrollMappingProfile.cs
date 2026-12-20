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
        _ = CreateMap<PayrollWageTypeRecord, PayrollWageTypeDto>()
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
        _ = CreateMap<PayrollSalaryCertificate, PayrollSalaryCertificateDto>()
            .ForMember(d => d.Box1Salary, o => o.MapFrom(s => FrontierDecimals.Money(s.Box1Salary)))
            .ForMember(d => d.Box2Benefits, o => o.MapFrom(s => FrontierDecimals.Money(s.Box2Benefits)))
            .ForMember(d => d.Box3Irregular, o => o.MapFrom(s => FrontierDecimals.Money(s.Box3Irregular)))
            .ForMember(d => d.Box4Capital, o => o.MapFrom(s => FrontierDecimals.Money(s.Box4Capital)))
            .ForMember(d => d.Box7Other, o => o.MapFrom(s => FrontierDecimals.Money(s.Box7Other)))
            .ForMember(d => d.Box8Gross, o => o.MapFrom(s => FrontierDecimals.Money(s.Box8Gross)))
            .ForMember(d => d.Box9SocialContributions, o => o.MapFrom(s => FrontierDecimals.Money(s.Box9SocialContributions)))
            .ForMember(d => d.Box10Pension, o => o.MapFrom(s => FrontierDecimals.Money(s.Box10Pension)))
            .ForMember(d => d.Box11Net, o => o.MapFrom(s => FrontierDecimals.Money(s.Box11Net)))
            .ForMember(d => d.Box12WithholdingTax, o => o.MapFrom(s => FrontierDecimals.Money(s.Box12WithholdingTax)))
            .ForMember(d => d.Box13Expenses, o => o.MapFrom(s => FrontierDecimals.Money(s.Box13Expenses)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollSwissSettings, PayrollSwissSettingsDto>()
            .ForMember(d => d.AhvEmployeeRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.AhvEmployeeRatePercent, 4)))
            .ForMember(d => d.AhvEmployerRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.AhvEmployerRatePercent, 4)))
            .ForMember(d => d.AhvAdministrationCostPercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.AhvAdministrationCostPercent, 4)))
            .ForMember(d => d.AlvEmployeeRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.AlvEmployeeRatePercent, 4)))
            .ForMember(d => d.AlvEmployerRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.AlvEmployerRatePercent, 4)))
            .ForMember(d => d.AlvAnnualCeiling, o => o.MapFrom(s => FrontierDecimals.Money(s.AlvAnnualCeiling)))
            .ForMember(d => d.UvgAnnualCeiling, o => o.MapFrom(s => FrontierDecimals.Money(s.UvgAnnualCeiling)))
            .ForMember(d => d.NbuEmployeeRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.NbuEmployeeRatePercent, 4)))
            .ForMember(d => d.BuEmployerRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.BuEmployerRatePercent, 4)))
            .ForMember(d => d.KtgEmployeeRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.KtgEmployeeRatePercent, 4)))
            .ForMember(d => d.KtgEmployerRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.KtgEmployerRatePercent, 4)))
            .ForMember(d => d.FakEmployerRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.FakEmployerRatePercent, 4)))
            .ForMember(d => d.BvgEmployerSharePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.BvgEmployerSharePercent, 4)))
            .ForMember(d => d.BvgRiskRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.BvgRiskRatePercent, 4)))
            .ForMember(d => d.PensionerAllowanceMonthly, o => o.MapFrom(s => FrontierDecimals.Money(s.PensionerAllowanceMonthly)))
            .ForMember(d => d.DefaultWorkCanton, o => o.MapFrom(s => s.DefaultCanton))
            .ForMember(d => d.WithholdingDebtorNumbers, o => o.MapFrom(s => PayrollStringList.Read(s.WithholdingDebtorNumbers)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollItalianSettings, PayrollItalianSettingsDto>()
            .ForMember(d => d.EmployeeInpsRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.EmployeeInpsRatePercent, 4)))
            .ForMember(d => d.EmployerInpsRatePercent, o => o.MapFrom(s => PayrollFigures.Fixed(s.EmployerInpsRatePercent, 4)))
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollShortTimeCase, PayrollShortTimeCaseDto>()
            .ForMember(d => d.Claims, o => o.Ignore())
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollShortTimeClaim, PayrollShortTimeClaimDto>()
            .ForMember(d => d.TotalLostHours, o => o.MapFrom(s => FrontierDecimals.Money(s.TotalLostHours)))
            .ForMember(d => d.TotalCompensation, o => o.MapFrom(s => FrontierDecimals.Money(s.TotalCompensation)))
            .ForMember(d => d.ReimbursedAmount, o => o.MapFrom(s => s.ReimbursedAmount == null ? null : FrontierDecimals.Money(s.ReimbursedAmount.Value)))
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<PayrollShortTimeClaimLine, PayrollShortTimeClaimLineDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.TargetHours, o => o.MapFrom(s => FrontierDecimals.Money(s.TargetHours)))
            .ForMember(d => d.WorkedHours, o => o.MapFrom(s => FrontierDecimals.Money(s.WorkedHours)))
            .ForMember(d => d.AbsenceHours, o => o.MapFrom(s => FrontierDecimals.Money(s.AbsenceHours)))
            .ForMember(d => d.OvertimeHours, o => o.MapFrom(s => FrontierDecimals.Money(s.OvertimeHours)))
            .ForMember(d => d.RegularAllowances, o => o.MapFrom(s => FrontierDecimals.Money(s.RegularAllowances)))
            .ForMember(d => d.InsuredSalary, o => o.MapFrom(s => FrontierDecimals.Money(s.InsuredSalary)))
            .ForMember(d => d.LostHours, o => o.MapFrom(s => FrontierDecimals.Money(s.LostHours)))
            .ForMember(d => d.HourlyWage, o => o.MapFrom(s => PayrollFigures.Fixed(s.HourlyWage, 4)))
            .ForMember(d => d.Compensation, o => o.MapFrom(s => FrontierDecimals.Money(s.Compensation)));
    }
}
