// <copyright file="CancelWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="CancelWorkOrderCommand"/>.</summary>
public sealed class CancelWorkOrderCommandValidator : AbstractValidator<CancelWorkOrderCommand>
{
    private const int ReasonLimit = 2000;

    /// <summary>Initializes a new instance of the <see cref="CancelWorkOrderCommandValidator"/> class.</summary>
    public CancelWorkOrderCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonLimit));
    }
}
