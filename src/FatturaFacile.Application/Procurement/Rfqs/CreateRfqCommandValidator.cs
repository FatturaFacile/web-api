// <copyright file="CreateRfqCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="CreateRfqCommand"/> (Laravel "StoreRfqRequest").
/// </summary>
public sealed class CreateRfqCommandValidator : AbstractValidator<CreateRfqCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRfqCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public CreateRfqCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Header(command, context);
            Deadline(command, context, DateOnly.FromDateTime(clock.UtcNow));
            RfqRules.Weights(context, command.EvaluationWeights, countPayment: false);
            Suppliers(command, context);
            if (command.Lines.Count > 0)
            {
                RfqRules.Lines(context, command.Lines);
            }
            else if (command.PurchaseRequisitionId is null)
            {
                context.AddFailure("lines", "The lines field is required when purchase requisition id is not present.");
            }
        });
    }

    private static void Header(CreateRfqCommand command, ValidationContext<CreateRfqCommand> context)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
        {
            context.AddFailure("title", "The title field is required.");
        }

        RfqRules.MaxLength(context, "title", command.Title, RfqRules.TitleMaxLength);
        RfqRules.MaxLength(context, "description", command.Description, RfqRules.DescriptionMaxLength);
        RfqRules.MaxLength(context, "incoterms", command.Incoterms, RfqRules.IncotermsMaxLength);
        RfqRules.MaxLength(context, "notes", command.Notes, RfqRules.NotesMaxLength);
        RfqRules.Currency(context, "currency_code", command.Currency);
    }

    private static void Deadline(CreateRfqCommand command, ValidationContext<CreateRfqCommand> context, DateOnly today)
    {
        if (command.SubmissionDeadline is null && command.ResponseDeadline is null)
        {
            context.AddFailure("submission_deadline", "The submission deadline field is required when response deadline is not present.");
            context.AddFailure("response_deadline", "The response deadline field is required when submission deadline is not present.");
        }

        if (command.ResponseDeadline is { } day && day < today)
        {
            context.AddFailure("response_deadline", "The response deadline field must be a date after or equal to today.");
        }
    }

    private static void Suppliers(CreateRfqCommand command, ValidationContext<CreateRfqCommand> context)
    {
        if (command.SupplierIds.Count == 0)
        {
            context.AddFailure("supplier_ids", "The supplier ids field is required.");
            return;
        }

        for (var index = 0; index < command.SupplierIds.Count; index++)
        {
            if (command.SupplierIds[index] == Guid.Empty)
            {
                var key = "supplier_ids." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, "The " + key.Replace('_', ' ').Replace('.', ' ') + " field must be a valid UUID.");
            }
        }
    }
}
