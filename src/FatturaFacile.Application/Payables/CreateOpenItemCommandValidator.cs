// <copyright file="CreateOpenItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the registration of a manual open item: the rules of the Laravel "StoreOpenItemRequest".
/// </summary>
public sealed partial class CreateOpenItemCommandValidator : OpenItemSkontoValidator<CreateOpenItemCommand>
{
    /// <summary>The longest document number.</summary>
    public const int DocumentNumberMaxLength = 100;

    /// <summary>The longest IBAN text.</summary>
    public const int IbanMaxLength = 40;

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The highest amount of a document.</summary>
    public const decimal MaxAmount = 9_999_999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateOpenItemCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The suppliers (tenant scoped).</param>
    public CreateOpenItemCommandValidator(IRepository<Contact> contacts)
        : base(c => c.SkontoPercentage, c => c.SkontoDays, mustBePresent: false)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        _ = RuleFor(c => c.SupplierId.Value)
            .NotNull()
            .WithMessage("The supplier id field is required.")
            .OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.SupplierId.Value)
            .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(contact => contact.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected supplier id is invalid.")
            .When(c => c.SupplierId.Value is not null)
            .OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Kind.Value)
            .Must(value => string.Equals(value, PayableKinds.Invoice, StringComparison.Ordinal) || string.Equals(value, PayableKinds.CreditNote, StringComparison.Ordinal))
            .WithMessage("The selected kind is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Kind.Value))
            .OverridePropertyName("kind");
        _ = RuleFor(c => c.DocumentNumber.Value)
            .NotEmpty()
            .WithMessage("The document number field is required.")
            .OverridePropertyName("document_number");
        _ = RuleFor(c => c.DocumentNumber.Value)
            .MaximumLength(DocumentNumberMaxLength)
            .WithMessage("The document number field must not be greater than 100 characters.")
            .OverridePropertyName("document_number");
        _ = RuleFor(c => c.DocumentDate.Value)
            .NotEmpty()
            .WithMessage("The document date field is required.")
            .OverridePropertyName("document_date");
        _ = RuleFor(c => c.DocumentDate.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The document date field must be a valid date.")
            .When(c => !string.IsNullOrWhiteSpace(c.DocumentDate.Value))
            .OverridePropertyName("document_date");
        _ = RuleFor(c => c.DueDate.Value)
            .NotEmpty()
            .WithMessage("The due date field is required.")
            .OverridePropertyName("due_date");
        _ = RuleFor(c => c.DueDate.Value)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The due date field must be a valid date.")
            .When(c => !string.IsNullOrWhiteSpace(c.DueDate.Value))
            .OverridePropertyName("due_date");
        _ = RuleFor(c => c.DueDate.Value)
            .Must((c, _) => PayableInputs.Day(c.DueDate.Value) >= PayableInputs.Day(c.DocumentDate.Value))
            .WithMessage("The due date field must be a date after or equal to document date.")
            .When(c => PayableInputs.Day(c.DueDate.Value) is not null && PayableInputs.Day(c.DocumentDate.Value) is not null)
            .OverridePropertyName("due_date");
        _ = RuleFor(c => c.Currency.Value)
            .NotEmpty()
            .WithMessage("The currency field is required.")
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.Currency.Value)
            .Must(value => value!.Trim().Length == 3)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrWhiteSpace(c.Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.Amount.Value)
            .NotNull()
            .WithMessage("The amount field is required.")
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.Amount.Value)
            .Must(value => value > 0m)
            .WithMessage("The amount field must be greater than 0.")
            .When(c => c.Amount.Value is not null)
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.Amount.Value)
            .Must(value => value <= MaxAmount)
            .WithMessage("The amount field must not be greater than 9999999999999.99.")
            .When(c => c.Amount.Value is not null)
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.CreditorIban.Value)
            .MaximumLength(IbanMaxLength)
            .WithMessage("The creditor iban field must not be greater than 40 characters.")
            .OverridePropertyName("creditor_iban");
        _ = RuleFor(c => c.CreditorIban.Value)
            .Must(value => IbanPattern.IsMatch(value!))
            .WithMessage("The creditor iban field format is invalid.")
            .When(c => !string.IsNullOrEmpty(c.CreditorIban.Value))
            .OverridePropertyName("creditor_iban");
        _ = RuleFor(c => c.Notes.Value)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }

    [GeneratedRegex(@"^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanPattern { get; }
}
