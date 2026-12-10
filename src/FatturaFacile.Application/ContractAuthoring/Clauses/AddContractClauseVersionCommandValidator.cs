// <copyright file="AddContractClauseVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Validates <see cref="AddContractClauseVersionCommand"/> (Laravel "AddClauseVersionRequest").
/// </summary>
public sealed class AddContractClauseVersionCommandValidator : AbstractValidator<AddContractClauseVersionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddContractClauseVersionCommandValidator"/> class.
    /// </summary>
    public AddContractClauseVersionCommandValidator()
    {
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(ContractAuthoringLimits.BodyMaxLength);
        _ = RuleFor(c => c.ChangeNote).MaximumLength(ContractClauseVersion.ChangeNoteMaxLength);
    }
}
