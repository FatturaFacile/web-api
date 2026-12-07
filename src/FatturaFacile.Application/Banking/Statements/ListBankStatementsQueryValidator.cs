// <copyright file="ListBankStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="ListBankStatementsQuery"/>: the status and the source format are known values and the IBAN is at most 34
/// characters long.
/// </summary>
public sealed class ListBankStatementsQueryValidator : AbstractValidator<ListBankStatementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListBankStatementsQueryValidator"/> class.
    /// </summary>
    public ListBankStatementsQueryValidator()
    {
        _ = When(q => q.Status is not null, () =>
            RuleFor(q => q.Status)
                .Must(value => BankingVocabulary.StatementStatuses.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected status is invalid.")
                .OverridePropertyName("status"));

        _ = When(q => q.SourceFormat is not null, () =>
            RuleFor(q => q.SourceFormat)
                .Must(value => BankingVocabulary.SourceFormats.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected source format is invalid.")
                .OverridePropertyName("source_format"));

        _ = When(q => q.Iban is not null, () =>
            RuleFor(q => q.Iban)
                .MaximumLength(BankAccount.IbanMaxLength)
                .WithMessage("The iban field must not be greater than 34 characters.")
                .OverridePropertyName("iban"));
    }
}
