// <copyright file="SaveMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="SaveMatrixCommand"/>.</summary>
public sealed class SaveMatrixCommandValidator : AbstractValidator<SaveMatrixCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveMatrixCommandValidator"/> class.</summary>
    public SaveMatrixCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.Matrix(failures, command));
    }
}
