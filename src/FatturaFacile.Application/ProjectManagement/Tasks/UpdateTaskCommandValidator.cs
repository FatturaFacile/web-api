// <copyright file="UpdateTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Validates <see cref="UpdateTaskCommand"/>.</summary>
public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTaskCommandValidator"/> class.</summary>
    public UpdateTaskCommandValidator()
    {
        this.Check((command, failures) =>
        {
            TaskRules.Check(failures, command, creating: false);
            ContractRules.Amount(failures, "progress_percentage", command.ProgressPercentage, Presence.RequiredWhenSent, 0m, 100m);
        });
    }
}
