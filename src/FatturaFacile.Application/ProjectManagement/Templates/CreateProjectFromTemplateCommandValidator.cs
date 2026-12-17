// <copyright file="CreateProjectFromTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Validates <see cref="CreateProjectFromTemplateCommand"/>; the project rules run in the handler.</summary>
public sealed class CreateProjectFromTemplateCommandValidator : AbstractValidator<CreateProjectFromTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateProjectFromTemplateCommandValidator"/> class.</summary>
    public CreateProjectFromTemplateCommandValidator()
    {
        this.Check((command, failures) =>
            _ = ContractRules.Filled(failures, "template_id", new Messaging.Optional<Guid?>(command.TemplateId), Presence.Required));
    }
}
