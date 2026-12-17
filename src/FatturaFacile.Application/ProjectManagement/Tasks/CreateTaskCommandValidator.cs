// <copyright file="CreateTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Validates <see cref="CreateTaskCommand"/>.</summary>
public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTaskCommandValidator"/> class.</summary>
    public CreateTaskCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "task_number", new Optional<string?>(command.TaskNumber), Presence.Required, 100);
            TaskRules.Check(failures, command, creating: true);
        });
    }
}
