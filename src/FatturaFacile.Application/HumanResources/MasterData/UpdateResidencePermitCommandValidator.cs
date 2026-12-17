// <copyright file="UpdateResidencePermitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Validates <see cref="UpdateResidencePermitCommand"/>.</summary>
public sealed class UpdateResidencePermitCommandValidator : AbstractValidator<UpdateResidencePermitCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateResidencePermitCommandValidator"/> class.</summary>
    public UpdateResidencePermitCommandValidator()
    {
        this.Check<UpdateResidencePermitCommand>((command, failures) => MasterDataValidation.CheckPermitChange(failures, command));
    }
}
