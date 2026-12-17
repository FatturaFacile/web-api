// <copyright file="ChangeProjectStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Validates <see cref="ChangeProjectStatusCommand"/>.</summary>
public sealed class ChangeProjectStatusCommandValidator : AbstractValidator<ChangeProjectStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeProjectStatusCommandValidator"/> class.</summary>
    public ChangeProjectStatusCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "status", new Optional<string?>(command.Status), Presence.Required, PrjVocabulary.StatusTargets);
            ContractRules.Text(failures, "reason", new Optional<string?>(command.Reason), Presence.Optional, 500);
        });
    }
}
