// <copyright file="ComputeFinancialSnapshotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Validates <see cref="ComputeFinancialSnapshotCommand"/>.</summary>
public sealed class ComputeFinancialSnapshotCommandValidator : AbstractValidator<ComputeFinancialSnapshotCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ComputeFinancialSnapshotCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public ComputeFinancialSnapshotCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            if (command.AsOf.Value is { } day && day > DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "as_of", "The as of field must be a date before or equal to today.");
            }
        });
    }
}
