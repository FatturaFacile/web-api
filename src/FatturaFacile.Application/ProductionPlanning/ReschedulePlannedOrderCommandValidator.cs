// <copyright file="ReschedulePlannedOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Validates <see cref="ReschedulePlannedOrderCommand"/>.</summary>
public sealed class ReschedulePlannedOrderCommandValidator : AbstractValidator<ReschedulePlannedOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReschedulePlannedOrderCommandValidator"/> class.</summary>
    public ReschedulePlannedOrderCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(ReschedulePlannedOrderCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
        _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Required);
        if (command.StartDate.Value is { } from && command.DueDate.Value is { } to && to < from)
        {
            MasterDataRules.Invalid(failures, "due_date");
        }
    }
}
