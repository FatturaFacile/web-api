// <copyright file="IssueDeferredInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="IssueDeferredInvoiceCommand"/>: one to 200 distinct delivery notes of the active tenant, and the overrides.
/// </summary>
public sealed class IssueDeferredInvoiceCommandValidator : AbstractValidator<IssueDeferredInvoiceCommand>
{
    /// <summary>
    /// The maximum number of delivery notes of a deferred invoice.
    /// </summary>
    public const int MaxNotes = 200;

    private readonly IRepository<DeliveryNote> _notes;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDeferredInvoiceCommandValidator"/> class.
    /// </summary>
    /// <param name="notes">The delivery note repository (scoped to the active tenant).</param>
    public IssueDeferredInvoiceCommandValidator(IRepository<DeliveryNote> notes)
    {
        _notes = notes;
        this.AddOverrideRules(c => c.Overrides);
        _ = RuleFor(c => c.DeliveryNoteIds.Value)
            .NotNull()
            .WithMessage("The delivery note ids field is required.")
            .OverridePropertyName("delivery_note_ids");
        _ = RuleFor(c => c.DeliveryNoteIds.Value)
            .Must(ids => ids!.Count >= 1)
            .WithMessage("The delivery note ids field must have at least 1 items.")
            .Must(ids => ids!.Count <= MaxNotes)
            .WithMessage("The delivery note ids field must not have more than 200 items.")
            .When(c => c.DeliveryNoteIds.Value is not null)
            .OverridePropertyName("delivery_note_ids");
        _ = RuleFor(c => c.DeliveryNoteIds.Value)
            .CustomAsync(CheckNotesAsync)
            .When(c => c.DeliveryNoteIds.Value is not null);
    }

    private async Task CheckNotesAsync(IReadOnlyList<string>? ids, ValidationContext<IssueDeferredInvoiceCommand> context, CancellationToken cancellationToken)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; index < ids!.Count; index++)
        {
            var key = "delivery_note_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParseExact(ids[index], "D", out var id))
            {
                context.AddFailure(key, $"The delivery note ids.{index.ToString(CultureInfo.InvariantCulture)} field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(key, $"The delivery note ids.{index.ToString(CultureInfo.InvariantCulture)} field has a duplicate value.");
            }
            else if (!await _notes.AnyAsync(n => n.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, $"The selected delivery note ids.{index.ToString(CultureInfo.InvariantCulture)} is invalid.");
            }
        }
    }
}
