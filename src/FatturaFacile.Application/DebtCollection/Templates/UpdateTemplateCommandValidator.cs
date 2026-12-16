// <copyright file="UpdateTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>Validates <see cref="UpdateTemplateCommand"/>.</summary>
public sealed class UpdateTemplateCommandValidator : AbstractValidator<UpdateTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTemplateCommandValidator"/> class.</summary>
    public UpdateTemplateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "subject", command.Subject, Presence.Optional, 255);
            ContractRules.Text(failures, "body", command.Body, Presence.Required, 20000);
        });
    }
}
