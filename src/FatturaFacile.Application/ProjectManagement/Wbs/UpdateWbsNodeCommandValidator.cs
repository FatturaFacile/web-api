// <copyright file="UpdateWbsNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Validates <see cref="UpdateWbsNodeCommand"/>.</summary>
public sealed class UpdateWbsNodeCommandValidator : AbstractValidator<UpdateWbsNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWbsNodeCommandValidator"/> class.</summary>
    public UpdateWbsNodeCommandValidator()
    {
        this.Check((command, failures) => WbsNodeRules.Check(failures, command, creating: false));
    }
}
