// <copyright file="CreateWbsNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Validates <see cref="CreateWbsNodeCommand"/>.</summary>
public sealed class CreateWbsNodeCommandValidator : AbstractValidator<CreateWbsNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWbsNodeCommandValidator"/> class.</summary>
    public CreateWbsNodeCommandValidator()
    {
        this.Check((command, failures) => WbsNodeRules.Check(failures, command, creating: true));
    }
}
