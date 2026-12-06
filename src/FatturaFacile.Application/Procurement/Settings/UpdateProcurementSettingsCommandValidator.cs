// <copyright file="UpdateProcurementSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Validates the update of the procurement settings (Laravel "UpdateProcurementSettingsRequest"): the fields that are sent must
/// be well formed, and an explicit null is refused because every setting has a value.
/// </summary>
public sealed class UpdateProcurementSettingsCommandValidator : AbstractValidator<UpdateProcurementSettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProcurementSettingsCommandValidator"/> class.
    /// </summary>
    public UpdateProcurementSettingsCommandValidator()
    {
        Percent("over_receipt_tolerance_percent", r => r.Input.OverReceiptTolerancePercent, bounded: true);
        Percent("under_receipt_tolerance_percent", r => r.Input.UnderReceiptTolerancePercent, bounded: true);
        Percent("price_tolerance_percent", r => r.Input.PriceTolerancePercent, bounded: true);
        Percent("price_tolerance_amount", r => r.Input.PriceToleranceAmount, bounded: false);
        Flag("block_invoice_on_mismatch", r => r.Input.BlockInvoiceOnMismatch);
        Flag("auto_generate_purchase_suggestions", r => r.Input.AutoGeneratePurchaseSuggestions);
        Flag("auto_convert_suggestions_to_draft_po", r => r.Input.AutoConvertSuggestionsToDraftPo);
        Flag("use_forecast_demand", r => r.Input.UseForecastDemand);
        Points("forecast_extra_cover_days", r => r.Input.ForecastExtraCoverDays, ProcurementSetting.MaxCoverDays);
        Points("ncr_penalty_minor", r => r.Input.NcrPenaltyMinor, ProcurementSetting.MaxPercent);
        Points("ncr_penalty_major", r => r.Input.NcrPenaltyMajor, ProcurementSetting.MaxPercent);
        Points("ncr_penalty_critical", r => r.Input.NcrPenaltyCritical, ProcurementSetting.MaxPercent);
        AccountCode();
        Policy();
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private void Percent(string field, Func<UpdateProcurementSettingsCommand, Optional<decimal?>> read, bool bounded)
    {
        var label = Label(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value is not null && ProcurementInputs.HasAtMostTwoDecimals(value.Value))
            .WithMessage($"The {label} field must have 0-2 decimal places.")
            .When(r => read(r).HasValue)
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value >= 0m)
            .WithMessage($"The {label} field must be at least 0.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
        if (bounded)
        {
            _ = RuleFor(r => read(r).Value)
                .Must(value => value <= ProcurementLimits.MaxPercent)
                .WithMessage($"The {label} field must not be greater than 100.")
                .When(r => read(r).Value is not null)
                .OverridePropertyName(field);
        }
    }

    private void Flag(string field, Func<UpdateProcurementSettingsCommand, Optional<bool?>> read) =>
        _ = RuleFor(r => read(r).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field must be true or false.")
            .When(r => read(r).HasValue)
            .OverridePropertyName(field);

    private void Points(string field, Func<UpdateProcurementSettingsCommand, Optional<int?>> read, int max)
    {
        var label = Label(field);
        _ = RuleFor(r => read(r).Value)
            .NotNull()
            .WithMessage($"The {label} field must be an integer.")
            .When(r => read(r).HasValue)
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value >= 0)
            .WithMessage($"The {label} field must be at least 0.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
        _ = RuleFor(r => read(r).Value)
            .Must(value => value <= max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.")
            .When(r => read(r).Value is not null)
            .OverridePropertyName(field);
    }

    private void AccountCode()
    {
        _ = RuleFor(r => r.Input.LandedCostClearingAccountCode.Value)
            .NotNull()
            .WithMessage("The landed cost clearing account code field must be a string.")
            .When(r => r.Input.LandedCostClearingAccountCode.HasValue)
            .OverridePropertyName("landed_cost_clearing_account_code");
        _ = RuleFor(r => r.Input.LandedCostClearingAccountCode.Value)
            .MaximumLength(ProcurementSetting.AccountCodeMaxLength)
            .WithMessage("The landed cost clearing account code field must not be greater than 20 characters.")
            .OverridePropertyName("landed_cost_clearing_account_code");
    }

    private void Policy()
    {
        _ = RuleFor(r => r.Input.BudgetEnforcementPolicy.Value)
            .NotNull()
            .WithMessage("The budget enforcement policy field must be a string.")
            .When(r => r.Input.BudgetEnforcementPolicy.HasValue)
            .OverridePropertyName("budget_enforcement_policy");
        _ = RuleFor(r => r.Input.BudgetEnforcementPolicy.Value)
            .Must(ProcurementSetting.IsValidPolicy)
            .WithMessage("The selected budget enforcement policy is invalid.")
            .When(r => r.Input.BudgetEnforcementPolicy.Value is not null)
            .OverridePropertyName("budget_enforcement_policy");
    }
}
