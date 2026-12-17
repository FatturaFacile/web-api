// <copyright file="CreateEmergencyContactCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Validates <see cref="CreateEmergencyContactCommand"/>.</summary>
public sealed class CreateEmergencyContactCommandValidator : AbstractValidator<CreateEmergencyContactCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateEmergencyContactCommandValidator"/> class.</summary>
    public CreateEmergencyContactCommandValidator()
    {
        this.Check<CreateEmergencyContactCommand>((command, failures) => MasterDataValidation.Check(failures, command, Presence.Required));
    }
}
