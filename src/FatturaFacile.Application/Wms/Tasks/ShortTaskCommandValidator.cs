// <copyright file="ShortTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="ShortTaskCommand"/>.
/// </summary>
public sealed class ShortTaskCommandValidator : AbstractValidator<ShortTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShortTaskCommandValidator"/> class.
    /// </summary>
    public ShortTaskCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, min: 0m, max: null);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, WmsTask.ReasonMaxLength);
        });
    }
}
