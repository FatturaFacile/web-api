// <copyright file="IssueMaterialsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="IssueMaterialsCommand"/>.</summary>
public sealed class IssueMaterialsCommandValidator : AbstractValidator<IssueMaterialsCommand>
{
    private const int MaxLines = 500;

    /// <summary>Initializes a new instance of the <see cref="IssueMaterialsCommandValidator"/> class.</summary>
    public IssueMaterialsCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(IssueMaterialsCommand command, ICollection<ValidationFailure> failures)
    {
        if (command.Lines.Value is not { Count: > 0 and <= MaxLines } lines)
        {
            ContractRules.Add(failures, "lines", "Between 1 and 500 lines are required.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
            _ = ContractRules.Filled(failures, prefix + "line_id", lines[index].LineId, Presence.Required);
            ContractRules.Amount(failures, prefix + "quantity", lines[index].Quantity, Presence.Required, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        }

        if (lines.Select(l => l.LineId.Value).Distinct().Take(lines.Count + 1).Count() != lines.Count)
        {
            MasterDataRules.Invalid(failures, "lines");
        }
    }
}
