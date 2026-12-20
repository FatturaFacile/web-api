// <copyright file="PublishPagoPaDebtPositionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Validates <see cref="PublishPagoPaDebtPositionsCommand"/>.</summary>
public sealed class PublishPagoPaDebtPositionsCommandValidator : AbstractValidator<PublishPagoPaDebtPositionsCommand>
{
    private const int BatchMax = 200;

    /// <summary>Initializes a new instance of the <see cref="PublishPagoPaDebtPositionsCommandValidator"/> class.</summary>
    public PublishPagoPaDebtPositionsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(PublishPagoPaDebtPositionsCommand command, ValidationContext<PublishPagoPaDebtPositionsCommand> context)
    {
        if (command.ConfigId is null)
        {
            context.AddFailure("config_id", "The config id field is required.");
        }

        if (command.Ids is not { Count: > 0 } && command.InvoiceIds is not { Count: > 0 })
        {
            context.AddFailure("ids", "The ids field is required when invoice ids is not present.");
            context.AddFailure("invoice_ids", "The invoice ids field is required when ids is not present.");
        }

        Batch(context, "ids", command.Ids);
        Batch(context, "invoice_ids", command.InvoiceIds);
    }

    private static void Batch(ValidationContext<PublishPagoPaDebtPositionsCommand> context, string field, IReadOnlyList<Guid?>? items)
    {
        if (items is null)
        {
            return;
        }

        if (items.Count > BatchMax)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not have more than {BatchMax} items."));
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (items[index] is null)
            {
                var key = string.Create(CultureInfo.InvariantCulture, $"{field}.{index}");
                context.AddFailure(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
            }
        }
    }
}
