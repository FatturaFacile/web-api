// <copyright file="CreateJournalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="CreateJournalCommand"/> with the rules of Laravel "StoreJournalEntryRequest". The batch is not checked against
/// its table, which is not ported; the projects of the lines must be projects of the company.
/// </summary>
public sealed class CreateJournalCommandValidator : AbstractValidator<CreateJournalCommand>
{
    /// <summary>
    /// The most books a journal can also be posted to.
    /// </summary>
    public const int MaxPostToLedgers = 3;

    /// <summary>
    /// The least number of lines of a journal.
    /// </summary>
    public const int MinLines = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateJournalCommandValidator"/> class.
    /// </summary>
    /// <param name="periods">The fiscal period repository.</param>
    /// <param name="accounts">The account repository.</param>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    /// <param name="projects">The projects.</param>
    public CreateJournalCommandValidator(
        IRepository<FiscalPeriod> periods,
        IRepository<LedgerAccount> accounts,
        IRepository<CostCenter> costCenters,
        IRepository<ProfitCenter> profitCenters,
        IProjectLookup projects)
    {
        ArgumentNullException.ThrowIfNull(projects);
        ArgumentNullException.ThrowIfNull(periods);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(costCenters);
        ArgumentNullException.ThrowIfNull(profitCenters);
        _ = When(c => c.FiscalPeriodId is not null, () =>
            RuleFor(c => c.FiscalPeriodId!.Value)
                .MustAsync((id, token) => periods.AnyAsync(p => p.Id == id, token))
                .WithMessage("The selected fiscal period id is invalid.")
                .OverridePropertyName("fiscal_period_id"));
        _ = RuleFor(c => c.PostingDate)
            .NotNull()
            .WithMessage("The posting date field is required.")
            .OverridePropertyName("posting_date");
        _ = When(c => c.AutoReverseOn is not null && c.PostingDate is not null, () =>
            RuleFor(c => c.AutoReverseOn!.Value)
                .Must((command, date) => date > command.PostingDate!.Value)
                .WithMessage("The auto reverse on field must be a date after posting date.")
                .OverridePropertyName("auto_reverse_on"));
        Choice(c => c.LedgerType, "ledger_type", JournalTypes.Ledgers);
        Choice(c => c.JournalType, "journal_type", JournalTypes.Manual);
        Choice(c => c.Status, "status", WriteStatuses);
        _ = RuleFor(c => c.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The description field is required.")
            .MaximumLength(JournalTypes.DescriptionMaxLength)
            .WithMessage($"The description field must not be greater than {JournalTypes.DescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("description");
        _ = When(c => c.SourceDocumentType is not null, () =>
            RuleFor(c => c.SourceDocumentType!)
                .Cascade(CascadeMode.Stop)
                .MaximumLength(JournalTypes.SourceTypeMaxLength)
                .WithMessage($"The source document type field must not be greater than {JournalTypes.SourceTypeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .Must(type => !JournalTypes.SystemSources.Contains(type, StringComparer.Ordinal))
                .WithMessage("The selected source document type is invalid.")
                .OverridePropertyName("source_document_type"));
        _ = RuleFor(c => c.PostToLedgers)
            .Custom((books, context) => ValidateBooks(books, context));
        _ = RuleFor(c => c.Lines)
            .CustomAsync((lines, context, token) => JournalLineRules.ValidateAsync(lines, MinLines, maximum: null, withPartners: true, accounts, costCenters, profitCenters, context, token));
        _ = RuleFor(c => c.Lines)
            .CustomAsync((lines, context, token) => CheckProjectsAsync(lines, projects, context, token));
    }

    /// <summary>
    /// Gets the statuses a journal can be written with.
    /// </summary>
    public static IReadOnlyList<string> WriteStatuses { get; } = [JournalStatuses.Draft, JournalStatuses.Posted];

    private static async Task CheckProjectsAsync(IReadOnlyList<JournalLineRequest>? lines, IProjectLookup projects, ValidationContext<CreateJournalCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; lines is not null && index < lines.Count; index++)
        {
            if (lines[index].ProjectId is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure("lines." + index.ToString(CultureInfo.InvariantCulture) + ".project_id", "The selected lines." + index.ToString(CultureInfo.InvariantCulture) + ".project id is invalid.");
            }
        }
    }

    private static void ValidateBooks(IReadOnlyList<string>? books, ValidationContext<CreateJournalCommand> context)
    {
        if (books is null)
        {
            return;
        }

        if (books.Count > MaxPostToLedgers)
        {
            context.AddFailure("post_to_ledgers", $"The post to ledgers field must not have more than {MaxPostToLedgers.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < books.Count; index++)
        {
            if (!ClosingLedgerBooks.Accepted.Contains(books[index], StringComparer.Ordinal))
            {
                context.AddFailure("post_to_ledgers." + index.ToString(CultureInfo.InvariantCulture), $"The selected post_to_ledgers.{index.ToString(CultureInfo.InvariantCulture)} is invalid.");
            }
        }
    }

    private void Choice(Func<CreateJournalCommand, string?> accessor, string name, IReadOnlyList<string> allowed)
    {
        _ = When(c => accessor(c) is not null, () =>
            RuleFor(c => accessor(c))
                .Must(value => allowed.Contains(value, StringComparer.Ordinal))
                .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.")
                .OverridePropertyName(name));
    }
}
