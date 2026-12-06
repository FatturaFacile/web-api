// <copyright file="UpdateRfqCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="UpdateRfqCommand"/> (Laravel "UpdateRfqRequest").
/// </summary>
public sealed class UpdateRfqCommandValidator : AbstractValidator<UpdateRfqCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRfqCommandValidator"/> class.
    /// </summary>
    public UpdateRfqCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Required(context, "title", command.Title.HasValue && string.IsNullOrWhiteSpace(command.Title.Value));
            Required(context, "currency_code", command.Currency.HasValue && string.IsNullOrWhiteSpace(command.Currency.Value));
            Required(context, "submission_deadline", command.SubmissionDeadline.HasValue && command.SubmissionDeadline.Value is null);
            RfqRules.MaxLength(context, "title", command.Title.Value, RfqRules.TitleMaxLength);
            RfqRules.MaxLength(context, "description", command.Description, RfqRules.DescriptionMaxLength);
            RfqRules.MaxLength(context, "incoterms", command.Incoterms, RfqRules.IncotermsMaxLength);
            RfqRules.MaxLength(context, "notes", command.Notes, RfqRules.NotesMaxLength);
            RfqRules.Currency(context, "currency_code", command.Currency.Value);
            RfqRules.Weights(context, command.EvaluationWeights, countPayment: true);
            if (command.SupplierIds is { } suppliers)
            {
                Suppliers(context, suppliers);
            }

            if (command.Lines is { } lines)
            {
                RfqRules.Lines(context, lines);
            }
        });
    }

    private static void Required(ValidationContext<UpdateRfqCommand> context, string field, bool missing)
    {
        if (missing)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field is required.");
        }
    }

    private static void Suppliers(ValidationContext<UpdateRfqCommand> context, IReadOnlyList<Guid> values)
    {
        if (values.Count == 0)
        {
            context.AddFailure("supplier_ids", "The supplier ids field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < values.Count; index++)
        {
            if (values[index] == Guid.Empty)
            {
                var key = "supplier_ids." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, "The " + key.Replace('_', ' ').Replace('.', ' ') + " field must be a valid UUID.");
            }
        }
    }
}
