// <copyright file="SaveEmployeeProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveEmployeeProfileCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveEmployeeProfileCommandHandler(PayrollEmployees employees, FrontierProfiles frontier, IRepository<PayrollEmployeeProfile> profiles, IMapper mapper)
    : IRequestHandler<SaveEmployeeProfileCommand, PayrollEmployeeProfileDto>
{
    /// <inheritdoc/>
    public Task<PayrollEmployeeProfileDto> Handle(SaveEmployeeProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyIdentity(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.SocialSecurityNumber = request.SocialSecurityNumber.Or(profile.SocialSecurityNumber);
        profile.Iban = request.Iban.Or(profile.Iban);
        profile.QrIban = request.QrIban.Or(profile.QrIban);
        profile.Gender = request.Gender.Or(profile.Gender);
        profile.CivilStatus = request.CivilStatus.Or(profile.CivilStatus);
        profile.BirthPlace = request.BirthPlace.Or(profile.BirthPlace);
        profile.BirthDate = request.BirthDate.Or(profile.BirthDate);
        profile.ItalianTaxCode = request.ItalianTaxCode.Or(profile.ItalianTaxCode);
        profile.SpouseWorkStatus = request.SpouseWorkStatus.Or(profile.SpouseWorkStatus);
        profile.ReligionCode = request.ReligionCode.Or(profile.ReligionCode);
        profile.ChurchTax = request.ChurchTax.Value ?? profile.ChurchTax;
        profile.SingleParentConcubinage = request.SingleParentConcubinage.Value ?? profile.SingleParentConcubinage;
    }

    private static void ApplyResidence(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.Street = request.Street.Or(profile.Street);
        profile.HouseNumber = request.HouseNumber.Or(profile.HouseNumber);
        profile.PostalCode = request.PostalCode.Or(profile.PostalCode);
        profile.City = request.City.Or(profile.City);
        profile.ResidenceCountry = request.ResidenceCountry.Value ?? profile.ResidenceCountry;
        profile.ResidenceCanton = request.ResidenceCanton.Or(profile.ResidenceCanton);
        profile.WorkCanton = request.WorkCanton.Or(profile.WorkCanton);
        profile.ResidencePermit = request.ResidencePermit.Or(profile.ResidencePermit);
        profile.RegionCode = request.RegionCode.Or(profile.RegionCode);
        profile.MunicipalityCode = request.MunicipalityCode.Or(profile.MunicipalityCode);
    }

    private static void ApplyContract(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.PayType = request.PayType.Value ?? profile.PayType;
        profile.SalaryInstallmentsPerYear = request.SalaryInstallmentsPerYear.Value ?? profile.SalaryInstallmentsPerYear;
        profile.HourlyWage = request.HourlyWage.Value ?? profile.HourlyWage;
        profile.WeeklyHours = request.WeeklyHours.Value ?? profile.WeeklyHours;
        profile.HolidayWeeks = request.HolidayWeeks.Value ?? profile.HolidayWeeks;
        profile.IsFixedTermContract = request.IsFixedTermContract.Value ?? profile.IsFixedTermContract;
        profile.CollectiveAgreementCode = request.CollectiveAgreementCode.Or(profile.CollectiveAgreementCode);
        profile.ContractLevel = request.ContractLevel.Or(profile.ContractLevel);
        profile.InpsQualification = request.InpsQualification.Or(profile.InpsQualification);
        profile.CclZone = request.CclZone.Or(profile.CclZone);
    }

    private static void ApplyTaxes(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.IsWithholdingTaxSubject = request.IsWithholdingTaxSubject.Value ?? profile.IsWithholdingTaxSubject;
        profile.WithholdingTaxCode = request.WithholdingTaxCode.Or(profile.WithholdingTaxCode);
        profile.WithholdingTaxRatePercent = request.WithholdingTaxRatePercent.Or(profile.WithholdingTaxRatePercent);
        profile.WaiveRetireeAllowance = request.WaiveRetireeAllowance.Value ?? profile.WaiveRetireeAllowance;
        profile.ExtrapolateQstToFullTime = request.ExtrapolateQstToFullTime.Value ?? profile.ExtrapolateQstToFullTime;
        profile.OtherEmploymentFtePercent = request.OtherEmploymentFtePercent.Value ?? profile.OtherEmploymentFtePercent;
        profile.QstRateDeterminingPercent = request.QstRateDeterminingPercent.Or(profile.QstRateDeterminingPercent);
    }

    private static void ApplyRates(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.NonOccupationalAccidentRatePercent = request.NonOccupationalAccidentRatePercent.Or(profile.NonOccupationalAccidentRatePercent);
        profile.OccupationalAccidentRatePercent = request.OccupationalAccidentRatePercent.Or(profile.OccupationalAccidentRatePercent);
        profile.DailySicknessRatePercent = request.DailySicknessRatePercent.Or(profile.DailySicknessRatePercent);
        profile.FamilyAllowanceFundRatePercent = request.FamilyAllowanceFundRatePercent.Or(profile.FamilyAllowanceFundRatePercent);
        profile.PensionFundEmployeeRatePercent = request.PensionFundEmployeeRatePercent.Or(profile.PensionFundEmployeeRatePercent);
        profile.RegionalSurchargeRatePercent = request.RegionalSurchargeRatePercent.Or(profile.RegionalSurchargeRatePercent);
        profile.MunicipalSurchargeRatePercent = request.MunicipalSurchargeRatePercent.Or(profile.MunicipalSurchargeRatePercent);
    }

    private static void ApplyFrontier(PayrollEmployeeProfile profile, SaveEmployeeProfileCommand request)
    {
        profile.FrontierRegime = request.FrontierRegime.Or(profile.FrontierRegime);
        profile.FrontierStatusValidFrom = request.FrontierStatusValidFrom.Or(profile.FrontierStatusValidFrom);
        profile.FrontierCommuneInZone = request.FrontierCommuneInZone.Or(profile.FrontierCommuneInZone);
        profile.FrontierReturnsDaily = request.FrontierReturnsDaily.Value ?? profile.FrontierReturnsDaily;
        profile.FrontierApply80PercentBasis = request.FrontierApply80PercentBasis.Value ?? profile.FrontierApply80PercentBasis;
        profile.SwissPermitType = request.SwissPermitType.Or(profile.SwissPermitType);
        profile.SwissPermitNumber = request.SwissPermitNumber.Or(profile.SwissPermitNumber);
        profile.SwissPermitValidUntil = request.SwissPermitValidUntil.Or(profile.SwissPermitValidUntil);
    }

    private async Task<PayrollEmployeeProfileDto> HandleCoreAsync(SaveEmployeeProfileCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var stored = await frontier.FindAsync(employee.Id, cancellationToken).ConfigureAwait(false);
        var profile = stored ?? FrontierProfiles.NewProfile(employee.Id);
        ApplyIdentity(profile, request);
        ApplyResidence(profile, request);
        ApplyContract(profile, request);
        ApplyTaxes(profile, request);
        ApplyRates(profile, request);
        ApplyFrontier(profile, request);
        if (stored is null)
        {
            // The answer is built before the row is saved, and it says whether the row belongs to the company
            profile.AssignTenant(employee.TenantId);
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        return mapper.Map<PayrollEmployeeProfileDto>(profile);
    }
}
