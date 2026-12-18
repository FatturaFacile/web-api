// <copyright file="CancelSalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="CancelSalCommand"/>.</summary>
public sealed class CancelSalCommandValidator : AbstractValidator<CancelSalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelSalCommandValidator"/> class.</summary>
    public CancelSalCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000));
    }
}
