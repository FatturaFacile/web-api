// <copyright file="CreateRfqFromRequisitionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="CreateRfqFromRequisitionsCommand"/> (Laravel "CreateRfqFromRequisitionsRequest").
/// </summary>
public sealed class CreateRfqFromRequisitionsCommandValidator : AbstractValidator<CreateRfqFromRequisitionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRfqFromRequisitionsCommandValidator"/> class.
    /// </summary>
    public CreateRfqFromRequisitionsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Ids(context, "purchase_requisition_ids", command.PurchaseRequisitionIds);
            if (command.LineIds is not null)
            {
                Ids(context, "line_ids", command.LineIds);
            }

            if (string.IsNullOrWhiteSpace(command.Title))
            {
                context.AddFailure("title", "The title field is required.");
            }

            RfqRules.MaxLength(context, "title", command.Title, RfqRules.TitleMaxLength);
            RfqRules.MaxLength(context, "description", command.Description, RfqRules.DescriptionMaxLength);
            RfqRules.MaxLength(context, "incoterms", command.Incoterms, RfqRules.IncotermsMaxLength);
            RfqRules.MaxLength(context, "notes", command.Notes, RfqRules.NotesMaxLength);
            RfqRules.Currency(context, "currency_code", command.Currency);
            if (command.SubmissionDeadline is null)
            {
                context.AddFailure("submission_deadline", "The submission deadline field is required.");
            }

            RfqRules.Weights(context, command.EvaluationWeights, countPayment: false);
            Ids(context, "supplier_ids", command.SupplierIds);
        });
    }

    private static void Ids(ValidationContext<CreateRfqFromRequisitionsCommand> context, string field, IReadOnlyList<Guid> values)
    {
        if (values.Count == 0)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < values.Count; index++)
        {
            if (values[index] == Guid.Empty)
            {
                var key = field + "." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, "The " + key.Replace('_', ' ').Replace('.', ' ') + " field must be a valid UUID.");
            }
        }
    }
}
