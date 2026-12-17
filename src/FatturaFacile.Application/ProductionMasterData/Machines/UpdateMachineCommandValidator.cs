// <copyright file="UpdateMachineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Validates a machine change.</summary>
public sealed class UpdateMachineCommandValidator : AbstractValidator<UpdateMachineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMachineCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateMachineCommandValidator(MachineReferences references)
    {
        this.Check((command, failures) => MachineRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, command.Id, cancellationToken));
    }
}
