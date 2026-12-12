// <copyright file="UpsertRmaPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Validates <see cref="UpsertRmaPolicyCommand"/> (Laravel "UpdatePolicyRequest").
/// </summary>
public sealed class UpsertRmaPolicyCommandValidator : AbstractValidator<UpsertRmaPolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertRmaPolicyCommandValidator"/> class.
    /// </summary>
    public UpsertRmaPolicyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, UpsertRmaPolicyCommand command)
    {
        _ = ContractRules.Filled(failures, "legal_entity_id", command.LegalEntityId, Presence.Optional);
        ContractRules.OneOf(failures, "fiscal_country", command.FiscalCountry, Presence.Required, RmaEngineCountries.All);
        ContractRules.Amount(failures, "return_window_days", ToDecimal(command.ReturnWindowDays), Presence.Required, 0m, RmaPolicy.WindowDaysMax);
        ContractRules.Amount(failures, "warranty_months", ToDecimal(command.WarrantyMonths), Presence.Required, 0m, RmaPolicy.WarrantyMonthsMax);
        ContractRules.Amount(failures, "restocking_fee_percent", command.RestockingFeePercent, Presence.Required, 0m, 100m);
        ContractRules.OneOf(failures, "default_carrier_code", command.DefaultCarrierCode, Presence.Optional, RmaEngineCarriers.All);
        _ = ContractRules.Filled(failures, "require_lot_match", command.RequireLotMatch, Presence.Optional);
        _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.Optional);
    }

    private static Messaging.Optional<decimal?> ToDecimal(Messaging.Optional<int?> value) =>
        value.HasValue ? new Messaging.Optional<decimal?>(value.Value) : default;
}
