// <copyright file="CompileOssReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="CompileOssReturnCommand"/>.</summary>
public sealed class CompileOssReturnCommandValidator : AbstractValidator<CompileOssReturnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompileOssReturnCommandValidator"/> class.</summary>
    public CompileOssReturnCommandValidator()
    {
        _ = RuleFor(c => c.RegimeType).NotEmpty().Must(v => OssRegimeTypes.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected regime type is invalid.");
        _ = RuleFor(c => c.QuarterPeriod).NotEmpty().Matches("^[1-9][0-9]{3}-Q[1-4]$");
    }
}
