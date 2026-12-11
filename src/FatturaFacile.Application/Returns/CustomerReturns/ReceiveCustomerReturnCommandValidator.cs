// <copyright file="ReceiveCustomerReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Validates <see cref="ReceiveCustomerReturnCommand"/> (Laravel "CustomerReturnReceiveRequest").
/// </summary>
public sealed class ReceiveCustomerReturnCommandValidator : AbstractValidator<ReceiveCustomerReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveCustomerReturnCommandValidator"/> class.
    /// </summary>
    public ReceiveCustomerReturnCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, ReceiveCustomerReturnCommand command)
    {
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
        var lines = command.Lines.Value;
        if (lines is null)
        {
            return;
        }

        if (lines.Count > ReceiveCustomerReturnCommand.MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {ReceiveCustomerReturnCommand.MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "id", lines[index].Id, Presence.Required);
            ContractRules.Amount(failures, prefix + "quantity_received", lines[index].QuantityReceived, Presence.Required, 0m, CreateCustomerReturnCommand.MaxQuantity);
        }
    }
}
