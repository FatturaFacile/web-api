// <copyright file="CreateRecurringJournalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="CreateRecurringJournalCommand"/> with the rules of Laravel "StoreRecurringJournalRequest".
/// </summary>
public sealed class CreateRecurringJournalCommandValidator : AbstractValidator<CreateRecurringJournalCommand>
{
    /// <summary>
    /// The least number of lines of a template.
    /// </summary>
    public const int MinLines = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRecurringJournalCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    public CreateRecurringJournalCommandValidator(
        IRepository<LedgerAccount> accounts,
        IRepository<CostCenter> costCenters,
        IRepository<ProfitCenter> profitCenters)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(costCenters);
        ArgumentNullException.ThrowIfNull(profitCenters);
        Text(c => c.Name, "name", RecurringStatuses.NameMaxLength);
        Text(c => c.Description, "description", RecurringStatuses.DescriptionMaxLength);
        _ = RuleFor(c => c.Frequency)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The frequency field is required.")
            .Must(value => RecurringStatuses.Frequencies.Contains(value!, StringComparer.Ordinal))
            .WithMessage("The selected frequency is invalid.")
            .OverridePropertyName("frequency");
        _ = RuleFor(c => c.StartDate)
            .NotNull()
            .WithMessage("The start date field is required.")
            .OverridePropertyName("start_date");
        _ = When(c => c.EndDate is not null && c.StartDate is not null, () =>
            RuleFor(c => c.EndDate!.Value)
                .Must((command, end) => end >= command.StartDate!.Value)
                .WithMessage("The end date field must be a date after or equal to start date.")
                .OverridePropertyName("end_date"));
        _ = RuleFor(c => c.Lines)
            .CustomAsync((lines, context, token) => JournalLineRules.ValidateAsync(lines, MinLines, RecurringStatuses.MaxLines, withPartners: false, accounts, costCenters, profitCenters, context, token));
    }

    private void Text(Func<CreateRecurringJournalCommand, string?> accessor, string name, int maxLength)
    {
        var label = name.Replace('_', ' ');
        _ = RuleFor(c => accessor(c))
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {label} field is required.")
            .MaximumLength(maxLength)
            .WithMessage($"The {label} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(name);
    }
}
