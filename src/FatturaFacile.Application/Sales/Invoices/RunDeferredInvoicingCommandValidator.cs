// <copyright file="RunDeferredInvoicingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="RunDeferredInvoicingCommand"/>.
/// </summary>
public sealed class RunDeferredInvoicingCommandValidator : AbstractValidator<RunDeferredInvoicingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunDeferredInvoicingCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository (scoped to the active tenant).</param>
    public RunDeferredInvoicingCommandValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(c => c.UpToDate.Value)
            .NotNull()
            .WithMessage("The up to date field is required.")
            .OverridePropertyName("up_to_date");
        _ = RuleFor(c => c.ContactId.Value)
            .MustAsync(async (id, token) => await contacts.AnyAsync(c => c.Id == id!.Value, token).ConfigureAwait(false))
            .WithMessage("The selected contact id is invalid.")
            .When(c => c.ContactId.Value is not null)
            .OverridePropertyName("contact_id");
        _ = RuleFor(c => c.Date.Value)
            .Must((command, date) => command.UpToDate.Value is not { } upTo || date >= upTo)
            .WithMessage("The date field must be a date after or equal to up to date.")
            .When(c => c.Date.Value is not null)
            .OverridePropertyName("date");
        _ = RuleFor(c => c.DueDate.Value)
            .Must((command, date) => command.UpToDate.Value is not { } upTo || date >= upTo)
            .WithMessage("The due date field must be a date after or equal to up to date.")
            .When(c => c.DueDate.Value is not null)
            .OverridePropertyName("due_date");
    }
}
