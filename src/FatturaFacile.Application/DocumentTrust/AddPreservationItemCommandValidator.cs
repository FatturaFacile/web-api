// <copyright file="AddPreservationItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="AddPreservationItemCommand"/>.</summary>
public sealed class AddPreservationItemCommandValidator : AbstractValidator<AddPreservationItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddPreservationItemCommandValidator"/> class.</summary>
    public AddPreservationItemCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.SourceId is null)
            {
                context.AddFailure("source_id", "The source id field is required.");
            }
            else if (command.SourceId == Guid.Empty)
            {
                context.AddFailure("source_id", "The source id field must be a valid UUID.");
            }

            Max(command.DocumentNumber, "document_number", 100, context);
            Max(command.CounterpartName, "counterpart_name", 255, context);
            Max(command.CounterpartVatNumber, "counterpart_vat_number", 40, context);
        });
    }

    private static void Max(string? value, string field, int limit, ValidationContext<AddPreservationItemCommand> context)
    {
        if (value is not null && value.Length > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters."));
        }
    }
}
