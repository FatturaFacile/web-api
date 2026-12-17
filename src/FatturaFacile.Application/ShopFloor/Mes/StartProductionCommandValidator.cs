// <copyright file="StartProductionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Mes;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Enums;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="StartProductionCommand"/>.</summary>
public sealed class StartProductionCommandValidator : AbstractValidator<StartProductionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartProductionCommandValidator"/> class.</summary>
    public StartProductionCommandValidator()
    {
        this.Check<StartProductionCommand>((command, failures) =>
        {
            MesCommandRules.Check(command, failures);
            ContractRules.OneOf(failures, "machine_mode", command.MachineMode, Presence.Optional, [.. Enum.GetValues<MesMachineMode>().Select(MesWire.ToWire)]);
        });
    }
}
