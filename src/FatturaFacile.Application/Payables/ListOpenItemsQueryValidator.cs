// <copyright file="ListOpenItemsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the open items list: the rules of the Laravel "OpenItemIndexRequest".
/// </summary>
public sealed class ListOpenItemsQueryValidator : AbstractValidator<ListOpenItemsQuery>
{
    private static readonly string[] Statuses =
    [
        PayableItemStatuses.Open,
        PayableItemStatuses.InProposal,
        PayableItemStatuses.Authorized,
        PayableItemStatuses.Paid,
        PayableItemStatuses.Disputed,
        PayableItemStatuses.Blocked,
    ];

    private static readonly string[] Kinds = [PayableKinds.Invoice, PayableKinds.CreditNote];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListOpenItemsQueryValidator"/> class.
    /// </summary>
    public ListOpenItemsQueryValidator()
    {
        Check(q => q.Filter.SupplierId, "supplier_id", value => PayableInputs.Id(value) is not null, "The supplier id field must be a valid UUID.");
        Check(q => q.Filter.Status, "status", value => Statuses.Contains(value, StringComparer.Ordinal), "The selected status is invalid.");
        Check(q => q.Filter.Kind, "kind", value => Kinds.Contains(value, StringComparer.Ordinal), "The selected kind is invalid.");
        Check(q => q.Filter.Currency, "currency", value => value.Trim().Length == 3, "The currency field must be 3 characters.");
        Check(q => q.Filter.DueFrom, "due_from", value => PayableInputs.Day(value) is not null, "The due from field must be a valid date.");
        Check(q => q.Filter.DueTo, "due_to", value => PayableInputs.Day(value) is not null, "The due to field must be a valid date.");
        Check(q => q.Filter.AsOf, "as_of", value => PayableInputs.Day(value) is not null, "The as of field must be a valid date.");
        Check(q => q.Filter.Search, "search", value => value.Length <= 100, "The search field must not be greater than 100 characters.");
        Check(q => q.Filter.OnlyPayable, "only_payable", PayableInputs.IsBoolean, "The only payable field must be true or false.");
        Check(q => q.Filter.SkontoEligible, "skonto_eligible", PayableInputs.IsBoolean, "The skonto eligible field must be true or false.");
        Check(q => q.Filter.PerPage, "per_page", value => PayableInputs.Number(value) is >= 1 and <= 200, "The per page field must be an integer between 1 and 200.");
        Check(q => q.Filter.Page, "page", value => PayableInputs.Number(value) is >= 1, "The page field must be an integer of at least 1.");
        _ = RuleFor(q => q.Filter.DueTo)
            .Must((q, _) => PayableInputs.Day(q.Filter.DueTo) >= PayableInputs.Day(q.Filter.DueFrom))
            .WithMessage("The due to field must be a date after or equal to due from.")
            .When(q => PayableInputs.Day(q.Filter.DueFrom) is not null && PayableInputs.Day(q.Filter.DueTo) is not null)
            .OverridePropertyName("due_to");
    }

    private void Check(Func<ListOpenItemsQuery, string?> read, string name, Func<string, bool> accepts, string message)
    {
        _ = RuleFor(q => read(q))
            .Must(value => accepts(value!))
            .WithMessage(message)
            .When(q => !string.IsNullOrWhiteSpace(read(q)))
            .OverridePropertyName(name);
    }
}
