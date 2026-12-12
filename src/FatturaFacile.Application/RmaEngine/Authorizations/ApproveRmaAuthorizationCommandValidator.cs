// <copyright file="ApproveRmaAuthorizationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Validates <see cref="ApproveRmaAuthorizationCommand"/> (Laravel "ApproveRmaRequest").
/// </summary>
public sealed class ApproveRmaAuthorizationCommandValidator : AbstractValidator<ApproveRmaAuthorizationCommand>
{
    /// <summary>The most lines an approval can carry.</summary>
    public const int MaxLines = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveRmaAuthorizationCommandValidator"/> class.
    /// </summary>
    public ApproveRmaAuthorizationCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, ApproveRmaAuthorizationCommand command)
    {
        Lines(failures, command);
        ContractRules.OneOf(failures, "carrier_code", command.CarrierCode, Presence.Optional, RmaEngineCarriers.All);
        _ = ContractRules.Filled(failures, "generate_label", command.GenerateLabel, Presence.Optional);
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
        ContractRules.Text(failures, "rejection_reason", command.RejectionReason, Presence.Optional, RmaAuthorization.NotesMaxLength);
    }

    private static void Lines(List<ValidationFailure> failures, ApproveRmaAuthorizationCommand command)
    {
        if (command.Lines.Value is not { } rows)
        {
            return;
        }

        if (rows.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "line_id", rows[index].LineId, Presence.Required);
            ContractRules.Amount(failures, prefix + "approved_qty", rows[index].ApprovedQty, Presence.Required, 0m, max: null);
        }
    }
}
