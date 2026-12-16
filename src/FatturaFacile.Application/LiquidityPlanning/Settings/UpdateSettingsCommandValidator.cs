// <copyright file="UpdateSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>Validates <see cref="UpdateSettingsCommand"/> (Laravel "SettingsRequest").</summary>
public sealed class UpdateSettingsCommandValidator : AbstractValidator<UpdateSettingsCommand>
{
    private const decimal Limit = 999_999_999_999m;
    private const int MaxEmails = 20;
    private const int MaxEmailLength = 190;

    /// <summary>Initializes a new instance of the <see cref="UpdateSettingsCommandValidator"/> class.</summary>
    public UpdateSettingsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "jurisdiction", command.Jurisdiction, Presence.Required, LiquidityLookups.Jurisdictions);
            ContractRules.Amount(failures, "share_capital", command.ShareCapital, Presence.Optional, 0m, Limit);
            ContractRules.Amount(failures, "legal_minimum_capital", command.LegalMinimumCapital, Presence.Optional, 0m, Limit);
            ContractRules.Amount(failures, "minimum_liquidity", command.MinimumLiquidity, Presence.Required, 0m, Limit);
            ContractRules.Amount(failures, "dscr_critical_threshold", command.DscrCriticalThreshold, Presence.Required, 0m, 100m);
            ContractRules.Amount(failures, "dscr_warning_threshold", command.DscrWarningThreshold, Presence.Required, 0m, 100m);
            ContractRules.Amount(failures, "max_pfn_ebitda", command.MaxPfnEbitda, Presence.Required, 0m, 1000m);
            ContractRules.Amount(failures, "ebitda_override", command.EbitdaOverride, Presence.Optional, -Limit, Limit);
            ContractRules.Amount(failures, "net_equity_override", command.NetEquityOverride, Presence.Optional, -Limit, Limit);
            ClmValidation.Whole(failures, "alert_cooldown_hours", command.AlertCooldownHours, Presence.Required, 1, 720);
            _ = ContractRules.Filled(failures, "email_alerts_enabled", command.EmailAlertsEnabled, Presence.Required);
            ClmValidation.Whole(failures, "collection_behavior_days", command.CollectionBehaviorDays, Presence.Required, 0, 180);
            ContractRules.Amount(failures, "payroll_monthly_override", command.PayrollMonthlyOverride, Presence.Optional, 0m, Limit);
            ClmValidation.Whole(failures, "payroll_pay_day", command.PayrollPayDay, Presence.Required, 1, 28);
            ContractRules.Amount(failures, "tax_monthly_estimate", command.TaxMonthlyEstimate, Presence.Optional, 0m, Limit);
            WarningNotBelowCritical(failures, command);
            Emails(failures, command);
        });
    }

    private static void WarningNotBelowCritical(ICollection<ValidationFailure> failures, UpdateSettingsCommand command)
    {
        if (command.DscrWarningThreshold.Value is { } warning && command.DscrCriticalThreshold.Value is { } critical && warning < critical)
        {
            ContractRules.Add(failures, "dscr_warning_threshold", "The dscr warning threshold field must be greater than or equal to dscr critical threshold.");
        }
    }

    private static void Emails(ICollection<ValidationFailure> failures, UpdateSettingsCommand command)
    {
        if (command.NotifyEmails.Value is not { } emails)
        {
            return;
        }

        if (emails.Count > MaxEmails)
        {
            ContractRules.Add(failures, "notify_emails", $"The notify emails field must not have more than {MaxEmails.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < emails.Count; index++)
        {
            var key = "notify_emails." + index.ToString(CultureInfo.InvariantCulture);
            if (emails[index].Length > MaxEmailLength)
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must not be greater than {MaxEmailLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }

            if (!EmailAddress.TryCreate(emails[index], out _))
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must be a valid email address.");
            }
        }
    }
}
