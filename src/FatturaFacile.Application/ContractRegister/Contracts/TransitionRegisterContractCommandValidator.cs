// <copyright file="TransitionRegisterContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractRegister;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates <see cref="TransitionRegisterContractCommand"/>.
/// </summary>
public sealed class TransitionRegisterContractCommandValidator : AbstractValidator<TransitionRegisterContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TransitionRegisterContractCommandValidator"/> class.
    /// </summary>
    public TransitionRegisterContractCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "status", command.Status, Presence.Required, ContractLifecycleStatuses.All);
            var terminating = string.Equals(command.Status.Value, ContractLifecycleStatuses.Terminated, StringComparison.Ordinal);
            ContractRules.Text(failures, "reason", command.Reason, terminating ? Presence.Required : Presence.Optional, ContractStatusChange.ReasonMaxLength);
        });
    }
}
