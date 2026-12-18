// <copyright file="SaveProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="SaveProfileCommand"/>.</summary>
public sealed class SaveProfileCommandValidator : AbstractValidator<SaveProfileCommand>
{
    private const int MinimumMinutes = 60;
    private const int MaximumWeeklyMinutes = 3600;
    private const int MaximumDailyMinutes = 1440;
    private const decimal MaximumSalary = 100_000_000m;
    private static readonly int[] LegalMaximums = [2700, 3000];

    /// <summary>Initializes a new instance of the <see cref="SaveProfileCommandValidator"/> class.</summary>
    public SaveProfileCommandValidator()
    {
        this.Check<SaveProfileCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "jurisdiction", command.Jurisdiction, Presence.Optional, AttJurisdictions.All);
            ContractRules.OneOf(failures, "swiss_seco_regime", command.SwissSecoRegime, Presence.Optional, AttRecordingRegimes.All);
            ContractRules.OneOf(failures, "tracking_mode", command.TrackingMode, Presence.Optional, AttTrackingModes.All);
            AttRules.CheckDate(failures, "waiver_signed_at", command.WaiverSignedAt);
            AttRules.CheckDate(failures, "gps_consent_accepted_at", command.GpsConsentAcceptedAt);
            ContractRules.Amount(failures, "annual_gross_salary_chf", command.AnnualGrossSalaryChf, Presence.Optional, 0m, MaximumSalary);
            AttRules.Range(failures, "weekly_contractual_minutes", command.WeeklyContractualMinutes, MinimumMinutes, MaximumWeeklyMinutes);
            AttRules.Range(failures, "contractual_daily_minutes", command.ContractualDailyMinutes, MinimumMinutes, MaximumDailyMinutes);
            if (command.SwissMaxWeeklyLegalMinutes.Or(fallback: null) is { } legal && !LegalMaximums.Contains(legal))
            {
                ContractRules.Add(failures, "swiss_max_weekly_legal_minutes", "The selected swiss max weekly legal minutes is invalid.");
            }

            ContractRules.Amount(failures, "telework_max_percentage", command.TeleworkMaxPercentage, Presence.Optional, 0m, 100m);
            AttRules.Range(failures, "meal_voucher_min_worked_minutes", command.MealVoucherMinWorkedMinutes, 0, MaximumDailyMinutes);
            ContractRules.Text(failures, "badge_identifier", command.BadgeIdentifier, Presence.Optional, 120);
        });
    }
}
