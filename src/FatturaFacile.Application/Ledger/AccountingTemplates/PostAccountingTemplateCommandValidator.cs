// <copyright file="PostAccountingTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Validates <see cref="PostAccountingTemplateCommand"/> with the rules of Laravel "InstantiateAccountingTemplateRequest".
/// </summary>
public sealed class PostAccountingTemplateCommandValidator : AccountingTemplateInputValidator<PostAccountingTemplateCommand>
{
    /// <summary>
    /// The longest journal description.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// The status of a journal that is not posted yet.
    /// </summary>
    public const string DraftStatus = "draft";

    /// <summary>
    /// The status of a posted journal.
    /// </summary>
    public const string PostedStatus = "posted";

    private static readonly string[] Statuses = [DraftStatus, PostedStatus];

    /// <summary>
    /// Initializes a new instance of the <see cref="PostAccountingTemplateCommandValidator"/> class.
    /// </summary>
    /// <param name="references">The lookup of the cost centers and of the fiscal periods.</param>
    public PostAccountingTemplateCommandValidator(ILedgerReferenceLookup references)
        : base(references)
    {
        _ = RuleFor(c => c.PostingDate)
            .NotNull()
            .WithMessage("The posting date field is required.")
            .OverridePropertyName("posting_date");
        _ = When(c => c.FiscalPeriodId is not null, () =>
            RuleFor(c => c.FiscalPeriodId)
                .MustAsync((id, token) => references.FiscalPeriodExistsAsync(id!.Value, token))
                .WithMessage("The selected fiscal period id is invalid.")
                .OverridePropertyName("fiscal_period_id"));
        _ = When(c => c.Description is not null, () =>
            RuleFor(c => c.Description)
                .MaximumLength(DescriptionMaxLength)
                .WithMessage($"The description field must not be greater than {DescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("description"));
        _ = When(c => c.Status is not null, () =>
            RuleFor(c => c.Status)
                .Must(status => Statuses.Contains(status, StringComparer.Ordinal))
                .WithMessage("The selected status is invalid.")
                .OverridePropertyName("status"));
        _ = When(c => c.PostToLedgers is not null, () =>
            RuleFor(c => c.PostToLedgers)
                .Custom((books, context) => ValidateBooks(books!, context)));
    }

    private static void ValidateBooks(IReadOnlyList<string> books, ValidationContext<PostAccountingTemplateCommand> context)
    {
        if (books.Count > AccountingTemplateRules.MaxLedgerBooks)
        {
            context.AddFailure("post_to_ledgers", $"The post to ledgers field must not have more than {AccountingTemplateRules.MaxLedgerBooks.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < books.Count; index++)
        {
            if (!AccountingTemplateRules.LedgerBooks.Contains(books[index], StringComparer.Ordinal))
            {
                var key = "post_to_ledgers." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, $"The selected {key} is invalid.");
            }
        }
    }
}
