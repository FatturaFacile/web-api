// <copyright file="ResolveInvoiceMatchPartiallyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="ResolveInvoiceMatchPartiallyCommand"/> (Laravel "PartialInvoiceResolutionRequest").
/// </summary>
public sealed class ResolveInvoiceMatchPartiallyCommandValidator : AbstractValidator<ResolveInvoiceMatchPartiallyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveInvoiceMatchPartiallyCommandValidator"/> class.
    /// </summary>
    public ResolveInvoiceMatchPartiallyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FulfilmentValidation.RequiredText(command.Reason, "reason", ProcurementLimits.CommentsMaxLength, context);
            CheckLines(command.LineIds, context);
        });
    }

    private static void CheckLines(IReadOnlyList<string>? lineIds, ValidationContext<ResolveInvoiceMatchPartiallyCommand> context)
    {
        if (lineIds is null || lineIds.Count == 0)
        {
            context.AddFailure("line_ids", "The line ids field is required.");
            return;
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < lineIds.Count; index++)
        {
            var field = "line_ids." + index.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (!Guid.TryParse(lineIds[index], out var id))
            {
                context.AddFailure(field, $"The {field} field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(field, $"The {field} field has a duplicate value.");
            }
        }
    }
}
