// <copyright file="EndStatusPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="EndStatusPeriodCommand"/>.</summary>
public sealed class EndStatusPeriodCommandValidator : AbstractValidator<EndStatusPeriodCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EndStatusPeriodCommandValidator"/> class.</summary>
    public EndStatusPeriodCommandValidator()
    {
        this.Check<EndStatusPeriodCommand>((command, failures) => LifecycleValidation.Reason(failures, command.Reason, Presence.Optional));
    }
}
