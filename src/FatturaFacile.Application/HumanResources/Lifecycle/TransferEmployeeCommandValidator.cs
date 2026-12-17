// <copyright file="TransferEmployeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="TransferEmployeeCommand"/>.</summary>
public sealed class TransferEmployeeCommandValidator : AbstractValidator<TransferEmployeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransferEmployeeCommandValidator"/> class.</summary>
    /// <param name="rules">The reference rules.</param>
    public TransferEmployeeCommandValidator(LifecycleValidation rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check<TransferEmployeeCommand>((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 500));
        this.CheckLookups<TransferEmployeeCommand>(rules.CheckAsync);
    }
}
