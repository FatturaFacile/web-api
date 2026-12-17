// <copyright file="UpdateEmergencyContactCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Validates <see cref="UpdateEmergencyContactCommand"/>.</summary>
public sealed class UpdateEmergencyContactCommandValidator : AbstractValidator<UpdateEmergencyContactCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateEmergencyContactCommandValidator"/> class.</summary>
    public UpdateEmergencyContactCommandValidator()
    {
        this.Check<UpdateEmergencyContactCommand>((command, failures) => MasterDataValidation.Check(failures, command, Presence.RequiredWhenSent));
    }
}
