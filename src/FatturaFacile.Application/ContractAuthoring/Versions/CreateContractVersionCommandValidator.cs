// <copyright file="CreateContractVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Validates <see cref="CreateContractVersionCommand"/> (Laravel "StoreDocumentVersionRequest").
/// </summary>
public sealed class CreateContractVersionCommandValidator : AbstractValidator<CreateContractVersionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractVersionCommandValidator"/> class.
    /// </summary>
    public CreateContractVersionCommandValidator()
    {
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(ContractAuthoringLimits.VersionBodyMaxLength);
        _ = RuleFor(c => c.Source)
            .Must(source => string.Equals(source, ContractDocumentVersion.EditSource, StringComparison.Ordinal) || string.Equals(source, ContractDocumentVersion.CounterpartySource, StringComparison.Ordinal))
            .When(c => c.Source is not null)
            .WithMessage("The selected source is invalid.");
        _ = RuleFor(c => c.Notes).MaximumLength(ContractDocumentVersion.NotesMaxLength);
    }
}
