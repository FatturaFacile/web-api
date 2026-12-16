// <copyright file="CancelLeaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Validates <see cref="CancelLeaseCommand"/>.</summary>
public sealed class CancelLeaseCommandValidator : AbstractValidator<CancelLeaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelLeaseCommandValidator"/> class.</summary>
    public CancelLeaseCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 2000));
    }
}
