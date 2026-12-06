// <copyright file="ListPayableItemsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the items list: the rules of the Laravel "PayablesItemsIndexRequest".
/// </summary>
public sealed class ListPayableItemsQueryValidator : AbstractValidator<ListPayableItemsQuery>
{
    private static readonly string[] Statuses = ["open", "in_batch", "authorized", "paid", "disputed", "blocked"];
    private static readonly string[] DocumentTypes = ["xml_invoice", "qr_bill", "manual_bill", "credit_note"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPayableItemsQueryValidator"/> class.
    /// </summary>
    public ListPayableItemsQueryValidator()
    {
        Check(q => q.Filter.SupplierId, "supplier_id", value => PayableInputs.Id(value) is not null, "The supplier id field must be a valid UUID.");
        Check(q => q.Filter.Status, "status", value => Statuses.Contains(value, StringComparer.Ordinal), "The selected status is invalid.");
        Check(q => q.Filter.DocumentType, "document_type", value => DocumentTypes.Contains(value, StringComparer.Ordinal), "The selected document type is invalid.");
        Check(q => q.Filter.Currency, "currency", value => value.Trim().Length == 3, "The currency field must be 3 characters.");
        Check(q => q.Filter.DueFrom, "due_from", value => PayableInputs.Day(value) is not null, "The due from field must be a valid date.");
        Check(q => q.Filter.DueTo, "due_to", value => PayableInputs.Day(value) is not null, "The due to field must be a valid date.");
        Check(q => q.Filter.SkontoOnly, "skonto_only", PayableInputs.IsBoolean, "The skonto only field must be true or false.");
        Check(q => q.Filter.OpenOnly, "open_only", PayableInputs.IsBoolean, "The open only field must be true or false.");
        Check(q => q.Filter.Search, "search", value => value.Length <= 100, "The search field must not be greater than 100 characters.");
        Check(q => q.Filter.PerPage, "per_page", value => PayableInputs.Number(value) is >= 1 and <= 200, "The per page field must be an integer between 1 and 200.");
        Check(q => q.Filter.Page, "page", value => PayableInputs.Number(value) is >= 1, "The page field must be an integer of at least 1.");
        _ = RuleFor(q => q.Filter.DueTo)
            .Must((q, _) => PayableInputs.Day(q.Filter.DueTo) >= PayableInputs.Day(q.Filter.DueFrom))
            .WithMessage("The due to field must be a date after or equal to due from.")
            .When(q => PayableInputs.Day(q.Filter.DueFrom) is not null && PayableInputs.Day(q.Filter.DueTo) is not null)
            .OverridePropertyName("due_to");
    }

    private void Check(Func<ListPayableItemsQuery, string?> read, string name, Func<string, bool> accepts, string message)
    {
        _ = RuleFor(q => read(q))
            .Must(value => accepts(value!))
            .WithMessage(message)
            .When(q => !string.IsNullOrWhiteSpace(read(q)))
            .OverridePropertyName(name);
    }
}
