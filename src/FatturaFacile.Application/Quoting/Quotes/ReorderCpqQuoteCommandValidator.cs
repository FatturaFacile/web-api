// <copyright file="ReorderCpqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Validates <see cref="ReorderCpqQuoteCommand"/> (Laravel "ReorderQuoteRequest").
/// </summary>
public sealed class ReorderCpqQuoteCommandValidator : AbstractValidator<ReorderCpqQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReorderCpqQuoteCommandValidator"/> class.
    /// </summary>
    public ReorderCpqQuoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            CheckSections(failures, command);
            CheckLines(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckSections(List<ValidationFailure> failures, ReorderCpqQuoteCommand command)
    {
        if (command.SectionOrder.Value is not { } order)
        {
            ContractRules.Add(failures, "section_order", "The section order field must be present.");
            return;
        }

        for (var index = 0; index < order.Count; index++)
        {
            if (!Guid.TryParse(order[index], out _))
            {
                ContractRules.Add(failures, "section_order." + index.ToString(CultureInfo.InvariantCulture), $"The section_order.{index.ToString(CultureInfo.InvariantCulture)} field must be a valid UUID.");
            }
        }
    }

    private static void CheckLines(List<ValidationFailure> failures, ReorderCpqQuoteCommand command)
    {
        if (command.LineOrder.Value is not { } order)
        {
            ContractRules.Add(failures, "line_order", "The line order field must be present.");
            return;
        }

        for (var index = 0; index < order.Count; index++)
        {
            var field = "line_order." + index.ToString(CultureInfo.InvariantCulture) + ".id";
            if (order[index].Id.Value is null)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }
        }
    }
}
