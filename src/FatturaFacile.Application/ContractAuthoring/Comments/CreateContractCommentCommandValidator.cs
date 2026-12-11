// <copyright file="CreateContractCommentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Validates <see cref="CreateContractCommentCommand"/> (Laravel "SaveContractCommentRequest").
/// </summary>
public sealed class CreateContractCommentCommandValidator : AbstractValidator<CreateContractCommentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractCommentCommandValidator"/> class.
    /// </summary>
    public CreateContractCommentCommandValidator()
    {
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(ContractAuthoringLimits.CommentMaxLength);
        _ = RuleFor(c => c.LineNumber).InclusiveBetween(1, ContractAuthoringLimits.MaxCommentLine).When(c => c.LineNumber is not null);
    }
}
