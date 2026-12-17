// <copyright file="SaveTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Validates <see cref="SaveTemplateCommand"/>.</summary>
public sealed class SaveTemplateCommandValidator : AbstractValidator<SaveTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveTemplateCommandValidator"/> class.</summary>
    public SaveTemplateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 50);
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 255);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            if (command.SourceProjectId.Value is null && (command.Structure is null || !TemplateStructures.IsValid(TemplateStructures.Parse(command.Structure))))
            {
                ContractRules.Add(failures, "structure", "The structure field must hold titled nodes and links between leaf nodes.");
            }
        });
    }
}
