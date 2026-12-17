// <copyright file="CreateResidencePermitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Validates <see cref="CreateResidencePermitCommand"/>.</summary>
public sealed class CreateResidencePermitCommandValidator : AbstractValidator<CreateResidencePermitCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateResidencePermitCommandValidator"/> class.</summary>
    public CreateResidencePermitCommandValidator()
    {
        this.Check<CreateResidencePermitCommand>((command, failures) => MasterDataValidation.CheckNewPermit(failures, command));
    }
}
