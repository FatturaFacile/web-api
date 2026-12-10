// <copyright file="CreateContractClauseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Validates <see cref="CreateContractClauseCommand"/> (Laravel "SaveClauseRequest" on POST): the code is unique in the company.
/// </summary>
public sealed class CreateContractClauseCommandValidator : AbstractValidator<CreateContractClauseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractClauseCommandValidator"/> class.
    /// </summary>
    /// <param name="clauses">The clauses.</param>
    public CreateContractClauseCommandValidator(IRepository<ContractClause> clauses)
    {
        ArgumentNullException.ThrowIfNull(clauses);
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(ContractClause.CodeMaxLength);
        _ = RuleFor(c => c.Code)
            .MustAsync(async (code, cancellationToken) => string.IsNullOrWhiteSpace(code) || !await clauses.AnyAsync(c => c.Code == code.Trim(), cancellationToken).ConfigureAwait(false))
            .WithMessage("The code has already been taken.");
        _ = RuleFor(c => c.Title).NotEmpty().MaximumLength(ContractClause.TitleMaxLength);
        _ = RuleFor(c => c.Category).MaximumLength(ContractClause.CategoryMaxLength);
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(ContractAuthoringLimits.BodyMaxLength);
        _ = RuleFor(c => c.ChangeNote).MaximumLength(ContractClauseVersion.ChangeNoteMaxLength);
    }
}
