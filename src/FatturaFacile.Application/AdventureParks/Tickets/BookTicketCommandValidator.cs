// <copyright file="BookTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Validates a booking.
/// </summary>
public sealed class BookTicketCommandValidator : AbstractValidator<BookTicketCommand>
{
    private const int MaxLines = 8;

    private const int MaxQuantity = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookTicketCommandValidator"/> class.
    /// </summary>
    public BookTicketCommandValidator()
    {
        _ = RuleFor(c => c.SlotId)
            .NotNull()
            .WithMessage("The slot id field is required.")
            .OverridePropertyName("slot_id");
        _ = RuleFor(c => c.SlotDate)
            .NotNull()
            .WithMessage("The slot date field is required.")
            .OverridePropertyName("slot_date");
        _ = RuleFor(c => c.ContactName)
            .NotEmpty()
            .WithMessage("The contact name field is required.")
            .MaximumLength(Ticket.ContactNameMaxLength)
            .WithMessage("The contact name field must not be greater than 150 characters.")
            .OverridePropertyName("contact_name");
        _ = RuleFor(c => c.ContactEmail)
            .EmailAddress()
            .WithMessage("The contact email field must be a valid email address.")
            .MaximumLength(Ticket.ContactEmailMaxLength)
            .WithMessage("The contact email field must not be greater than 190 characters.")
            .When(c => !string.IsNullOrEmpty(c.ContactEmail))
            .OverridePropertyName("contact_email");
        _ = RuleFor(c => c.ContactPhone)
            .MaximumLength(Ticket.ContactPhoneMaxLength)
            .WithMessage("The contact phone field must not be greater than 40 characters.")
            .OverridePropertyName("contact_phone");
        _ = RuleFor(c => c.PaymentStatus)
            .Must(value => string.IsNullOrEmpty(value) || PaymentStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected payment status is invalid.")
            .OverridePropertyName("payment_status");
        _ = RuleFor(c => c.Lines)
            .NotEmpty()
            .WithMessage("The lines field is required.")
            .Must(lines => lines is null || lines.Count <= MaxLines)
            .WithMessage("The lines field must not have more than 8 items.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c).Custom(ValidateLines);
    }

    private static void ValidateLines(BookTicketCommand command, ValidationContext<BookTicketCommand> context)
    {
        var lines = command.Lines ?? [];
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var path = string.Create(CultureInfo.InvariantCulture, $"lines.{index}");
            if (string.IsNullOrEmpty(line.Size))
            {
                context.AddFailure(path + ".size", $"The {path}.size field is required.");
            }
            else if (!AdventureParksDefaults.BookableSizes.Contains(line.Size, StringComparer.Ordinal))
            {
                context.AddFailure(path + ".size", $"The selected {path}.size is invalid.");
            }

            if (line.Quantity is null)
            {
                context.AddFailure(path + ".quantity", $"The {path}.quantity field is required.");
            }
            else if (line.Quantity < 1)
            {
                context.AddFailure(path + ".quantity", $"The {path}.quantity field must be at least 1.");
            }
            else if (line.Quantity > MaxQuantity)
            {
                context.AddFailure(path + ".quantity", $"The {path}.quantity field must not be greater than 200.");
            }
        }
    }
}
