// <copyright file="ExecuteCutoverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates the cutover options.</summary>
public sealed class ExecuteCutoverCommandValidator : AbstractValidator<ExecuteCutoverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteCutoverCommandValidator"/> class.</summary>
    public ExecuteCutoverCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.Text(failures, "lot_serial_cutover_code", command.LotSerialCutoverCode, Presence.Optional, 80));
    }
}
