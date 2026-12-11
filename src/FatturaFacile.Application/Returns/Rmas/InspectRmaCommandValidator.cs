// <copyright file="InspectRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="InspectRmaCommand"/> (Laravel "RmaInspectRequest").
/// </summary>
public sealed class InspectRmaCommandValidator : AbstractValidator<InspectRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InspectRmaCommandValidator"/> class.
    /// </summary>
    public InspectRmaCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, InspectRmaCommand command)
    {
        var lines = command.Lines.Value;
        if (lines is null)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            _ = ContractRules.Filled(failures, prefix + "id", line.Id, Presence.Required);
            ContractRules.Amount(failures, prefix + "quantity_inspected", line.QuantityInspected, Presence.Optional, 0m, RmaLineRules.MaxQuantity, minExclusive: true);
            ContractRules.OneOf(failures, prefix + "disposition", line.Disposition, Presence.Required, RmaDispositions.All);
            _ = ContractRules.Filled(failures, prefix + "warehouse_id", line.WarehouseId, Presence.Optional);
            _ = ContractRules.Filled(failures, prefix + "supplier_id", line.SupplierId, Presence.Optional);
            ContractRules.Text(failures, prefix + "notes", line.Notes, Presence.Optional, RmaLine.NotesMaxLength);
        }
    }
}
