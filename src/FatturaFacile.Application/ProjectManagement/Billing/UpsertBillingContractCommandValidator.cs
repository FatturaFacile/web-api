// <copyright file="UpsertBillingContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="UpsertBillingContractCommand"/>.</summary>
public sealed class UpsertBillingContractCommandValidator : AbstractValidator<UpsertBillingContractCommand>
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="UpsertBillingContractCommandValidator"/> class.</summary>
    public UpsertBillingContractCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "billing_model", command.BillingModel, Presence.Required, PrjBillingVocabulary.Models);
            ContractRules.OneOf(failures, "fiscal_jurisdiction", command.FiscalJurisdiction, Presence.Optional, PrjBillingVocabulary.Jurisdictions);
            Exact(failures, "currency_code", command.CurrencyCode, 3, alphanumeric: false);
            ContractRules.Amount(failures, "contract_total_value", command.ContractTotalValue, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "advance_payment_percent", command.AdvancePaymentPercent, Presence.Optional, 0m, 100m);
            ContractRules.Amount(failures, "advance_payment_amount", command.AdvancePaymentAmount, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "retention_guarantee_percent", command.RetentionGuaranteePercent, Presence.Optional, 0m, 100m);
            ContractRules.OneOf(failures, "retention_release_rule", command.RetentionReleaseRule, Presence.Optional, PrjBillingVocabulary.ReleaseRules);
            ContractRules.Amount(failures, "cap_amount", command.CapAmount, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "markup_percent", command.MarkupPercent, Presence.Optional, 0m, 1000m);
            ContractRules.Amount(failures, "prepaid_hours_allowance", command.PrepaidHoursAllowance, Presence.Optional, 0m, 99_999_999m);
            ContractRules.Amount(failures, "prepaid_amount_allowance", command.PrepaidAmountAllowance, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "low_balance_alert_threshold_percent", command.LowBalanceAlertThresholdPercent, Presence.Optional, 0m, 100m);
            Exact(failures, "cig", command.Cig, 10, alphanumeric: true);
            Exact(failures, "cup", command.Cup, 15, alphanumeric: true);
            ContractRules.Text(failures, "contract_reference", command.ContractReference, Presence.Optional, 100);
            ContractRules.WholeNumber(failures, "expected_version", command.ExpectedVersion, Presence.Optional, 1);
        });
    }

    private static void Exact(ICollection<ValidationFailure> failures, string field, Optional<string?> value, int length, bool alphanumeric)
    {
        if (!ContractRules.Filled(failures, field, Marker(value), Presence.Optional))
        {
            return;
        }

        var text = value.Value!;
        if (text.Length != length)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (alphanumeric && !text.All(char.IsAsciiLetterOrDigit))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must only contain letters and numbers.");
        }
    }

    private static Optional<bool?> Marker(Optional<string?> value) => value.Value is null ? default : new Optional<bool?>(value: true);
}
