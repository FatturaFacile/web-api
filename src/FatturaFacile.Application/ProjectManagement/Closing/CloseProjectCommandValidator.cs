// <copyright file="CloseProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Validates <see cref="CloseProjectCommand"/>.</summary>
public sealed class CloseProjectCommandValidator : AbstractValidator<CloseProjectCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseProjectCommandValidator"/> class.</summary>
    public CloseProjectCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000));
    }
}
