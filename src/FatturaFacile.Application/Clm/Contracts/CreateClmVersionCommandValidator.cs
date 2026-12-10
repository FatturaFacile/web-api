// <copyright file="CreateClmVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="CreateClmVersionCommand"/> (Laravel "StoreClmVersionRequest").
/// </summary>
public sealed class CreateClmVersionCommandValidator : AbstractValidator<CreateClmVersionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateClmVersionCommandValidator"/> class.
    /// </summary>
    public CreateClmVersionCommandValidator()
    {
        _ = RuleFor(c => c.ChangeSummary).NotEmpty().MaximumLength(ClmContractVersion.SummaryMaxLength);
    }
}
