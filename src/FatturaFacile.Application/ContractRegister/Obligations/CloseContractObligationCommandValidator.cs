// <copyright file="CloseContractObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Validates <see cref="CloseContractObligationCommand"/>: the note is at most 1000 characters.
/// </summary>
public sealed class CloseContractObligationCommandValidator : AbstractValidator<CloseContractObligationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloseContractObligationCommandValidator"/> class.
    /// </summary>
    public CloseContractObligationCommandValidator()
    {
        _ = RuleFor(c => c.Note).MaximumLength(ContractObligation.NoteMaxLength);
        _ = RuleFor(c => c.Outcome).Must(o => string.Equals(o, ContractObligationStatuses.Completed, StringComparison.Ordinal) || string.Equals(o, ContractObligationStatuses.Waived, StringComparison.Ordinal));
    }
}
