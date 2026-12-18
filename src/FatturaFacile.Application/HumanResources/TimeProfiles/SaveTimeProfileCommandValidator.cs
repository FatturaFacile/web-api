// <copyright file="SaveTimeProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.TimeTracking;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>
/// Validates <see cref="SaveTimeProfileCommand"/>. Without a dated, valid agreement the employer could not prove the
/// regime during an inspection (art. 73a and 73b OLL 1), so the agreement fields are required as soon as the recording is
/// not the detailed one.
/// </summary>
public sealed class SaveTimeProfileCommandValidator : AbstractValidator<SaveTimeProfileCommand>
{
    /// <summary>The lowest autonomy of the simplified recording, in percent (art. 73b OLL 1).</summary>
    public const int MinimumAutonomyPercent = 25;

    /// <summary>The lowest annual gross salary (exclusive) of the waiver, in francs (art. 73a OLL 1).</summary>
    public const decimal WaiverMinimumAnnualSalary = 120_000m;

    private const int MaximumWeeklyHours = 168;

    private static readonly int[] LegalMaximums = [45, 50];

    private static readonly string[] AgreementBases = ["collective", "individual"];

    /// <summary>Initializes a new instance of the <see cref="SaveTimeProfileCommandValidator"/> class.</summary>
    public SaveTimeProfileCommandValidator()
    {
        this.Check<SaveTimeProfileCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "mode", command.Mode, Presence.Required, TimeRecordingMode.All);
            var mode = command.Mode.Or(fallback: null);
            var simplified = string.Equals(mode, TimeRecordingMode.Simplified, StringComparison.Ordinal);
            var waived = string.Equals(mode, TimeRecordingMode.Waived, StringComparison.Ordinal);
            var agreed = simplified || waived ? Presence.Required : Presence.Optional;
            var agreementDate = ContractRules.Filled(failures, "agreement_date", command.AgreementDate, agreed) ? command.AgreementDate.Value : null;
            var validFrom = ContractRules.Filled(failures, "agreement_valid_from", command.AgreementValidFrom, agreed) ? command.AgreementValidFrom.Value : null;
            if (agreementDate is { } signed && validFrom is { } begins && begins < signed)
            {
                ContractRules.Add(failures, "agreement_valid_from", "The agreement valid from field must be a date after or equal to agreement date.");
            }

            if (validFrom is { } from && command.AgreementValidTo.Or(fallback: null) is { } until && until < from)
            {
                ContractRules.Add(failures, "agreement_valid_to", "The agreement valid to field must be a date after or equal to agreement valid from.");
            }

            ContractRules.OneOf(failures, "agreement_basis", command.AgreementBasis, simplified ? Presence.Required : Presence.Optional, AgreementBases);
            if (ContractRules.Filled(failures, "autonomy_percent", command.AutonomyPercent, simplified ? Presence.Required : Presence.Optional)
                && command.AutonomyPercent.Value!.Value is < MinimumAutonomyPercent or > 100)
            {
                ContractRules.Add(failures, "autonomy_percent", $"The autonomy percent field must be between {MinimumAutonomyPercent} and 100.");
            }

            ContractRules.Text(failures, "collective_agreement_reference", command.CollectiveAgreementReference, waived ? Presence.Required : Presence.Optional, 120);
            ContractRules.Amount(failures, "annual_gross_salary", command.AnnualGrossSalary, waived ? Presence.Required : Presence.Optional, waived ? WaiverMinimumAnnualSalary : null, max: null, minExclusive: true);
            CheckDecimals(failures, "annual_gross_salary", command.AnnualGrossSalary);
            if (ContractRules.Filled(failures, "legal_max_weekly_hours", command.LegalMaxWeeklyHours, Presence.Required)
                && !LegalMaximums.Contains(command.LegalMaxWeeklyHours.Value!.Value))
            {
                ContractRules.Add(failures, "legal_max_weekly_hours", "The selected legal max weekly hours is invalid.");
            }

            ContractRules.Amount(failures, "weekly_hours", command.WeeklyHours, Presence.Required, 0m, MaximumWeeklyHours);
            CheckDecimals(failures, "weekly_hours", command.WeeklyHours);
            if (ContractRules.Filled(failures, "work_days_per_week", command.WorkDaysPerWeek, Presence.Required)
                && command.WorkDaysPerWeek.Value!.Value is < 1 or > 7)
            {
                ContractRules.Add(failures, "work_days_per_week", "The work days per week field must be between 1 and 7.");
            }

            if (command.HireDate.Or(fallback: null) is { } hired && command.TerminationDate.Or(fallback: null) is { } ended && ended < hired)
            {
                ContractRules.Add(failures, "termination_date", "The termination date field must be a date after or equal to hire date.");
            }

            if (command.Canton.Or(fallback: null) is { } canton && !SwissHolidayCalendar.Cantons.Contains(canton.Trim().ToUpperInvariant(), StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "canton", "The selected canton is invalid.");
            }

            if (command.Jurisdiction.Or(fallback: null) is { } jurisdiction && !TimeJurisdictions.All.Contains(jurisdiction.Trim().ToUpperInvariant(), StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }

            TimeValidation.CheckReason(failures, command.Reason, Presence.Optional);
        });
    }

    private static void CheckDecimals(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, Optional<decimal?> value)
    {
        if (value.Or(fallback: null) is { } number && decimal.Round(number, 2, MidpointRounding.AwayFromZero) != number)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }
}
