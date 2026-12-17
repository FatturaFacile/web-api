// <copyright file="UpdateCmmsSparePartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Validates <see cref="UpdateCmmsSparePartCommand"/>.</summary>
public sealed class UpdateCmmsSparePartCommandValidator : AbstractValidator<UpdateCmmsSparePartCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCmmsSparePartCommandValidator"/> class.</summary>
    public UpdateCmmsSparePartCommandValidator()
    {
        this.Check((command, failures) => CmmsSparePartRules.Check(failures, command));
    }
}
