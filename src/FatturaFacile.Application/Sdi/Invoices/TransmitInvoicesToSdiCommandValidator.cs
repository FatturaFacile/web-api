// <copyright file="TransmitInvoicesToSdiCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Validates <see cref="TransmitInvoicesToSdiCommand"/>.
/// </summary>
public sealed class TransmitInvoicesToSdiCommandValidator : AbstractValidator<TransmitInvoicesToSdiCommand>
{
    /// <summary>
    /// The largest number of invoices of a request.
    /// </summary>
    public const int MaxInvoices = 100;

    private const string Field = "invoice_ids";

    /// <summary>
    /// Initializes a new instance of the <see cref="TransmitInvoicesToSdiCommandValidator"/> class.
    /// </summary>
    public TransmitInvoicesToSdiCommandValidator()
    {
        _ = RuleFor(c => c.InvoiceIds)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("The invoice ids field is required.")
            .OverridePropertyName(Field);
        _ = RuleFor(c => c.InvoiceIds)
            .Must(ids => ids!.Count <= MaxInvoices)
            .WithMessage($"The invoice ids field must not have more than {MaxInvoices} items.")
            .When(c => c.InvoiceIds is not null)
            .OverridePropertyName(Field);
        _ = RuleFor(c => c.InvoiceIds).Custom(CheckItems).When(c => c.InvoiceIds is { Count: <= MaxInvoices });
    }

    private static void CheckItems(IReadOnlyList<string>? ids, ValidationContext<TransmitInvoicesToSdiCommand> context)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; index < ids!.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"{Field}.{index}");
            if (!Guid.TryParseExact(ids[index], "D", out var id))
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
