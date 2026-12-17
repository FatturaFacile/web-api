// <copyright file="SuspendPhaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Mes;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Enums;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="SuspendPhaseCommand"/>.</summary>
public sealed class SuspendPhaseCommandValidator : AbstractValidator<SuspendPhaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SuspendPhaseCommandValidator"/> class.</summary>
    public SuspendPhaseCommandValidator()
    {
        this.Check<SuspendPhaseCommand>((command, failures) =>
        {
            MesCommandRules.Check(command, failures);
            ContractRules.OneOf(failures, "reason", command.Reason, Presence.Required, [.. Enum.GetValues<MesSuspensionReason>().Select(MesWire.ToWire)]);
        });
    }
}
