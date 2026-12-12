// <copyright file="ConfirmTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="ConfirmTaskCommand"/>.
/// </summary>
public sealed class ConfirmTaskCommandValidator : AbstractValidator<ConfirmTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmTaskCommandValidator"/> class.
    /// </summary>
    public ConfirmTaskCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, min: 0m, max: null, minExclusive: true));
    }
}
