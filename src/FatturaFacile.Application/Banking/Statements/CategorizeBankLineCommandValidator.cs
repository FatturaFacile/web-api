// <copyright file="CategorizeBankLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="CategorizeBankLineCommand"/>: the category is required and known, the ledger account code has the shape of
/// a code and exists, the notes are at most 1000 characters.
/// </summary>
public sealed class CategorizeBankLineCommandValidator : AbstractValidator<CategorizeBankLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategorizeBankLineCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The ledger account repository.</param>
    public CategorizeBankLineCommandValidator(IRepository<LedgerAccount> accounts)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        _ = RuleFor(c => c.Category.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The category field is required.")
            .Must(value => BankingVocabulary.NonInvoiceCategories.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected category is invalid.")
            .OverridePropertyName("category");

        _ = When(c => c.LedgerAccountCode.Value is not null, () =>
            RuleFor(c => c.LedgerAccountCode.Value)
                .Cascade(CascadeMode.Stop)
                .Must(BankingVocabulary.IsLedgerAccountCode)
                .WithMessage("The ledger account code field format is invalid.")
                .MustAsync(async (code, cancellationToken) => await accounts.AnyAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected ledger account code is invalid.")
                .OverridePropertyName("ledger_account_code"));

        _ = When(c => c.Notes.Value is not null, () =>
            RuleFor(c => c.Notes.Value)
                .MaximumLength(BankStatementLine.NotesMaxLength)
                .WithMessage("The notes field must not be greater than 1000 characters.")
                .OverridePropertyName("notes"));
    }
}
