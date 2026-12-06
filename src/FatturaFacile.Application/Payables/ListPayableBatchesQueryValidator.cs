// <copyright file="ListPayableBatchesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the batches list: the rules of the Laravel "PayablesBatchIndexRequest".
/// </summary>
public sealed class ListPayableBatchesQueryValidator : AbstractValidator<ListPayableBatchesQuery>
{
    private static readonly string[] Statuses = ["draft", "pending_approval", "approved", "rejected", "executed", "cancelled"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPayableBatchesQueryValidator"/> class.
    /// </summary>
    public ListPayableBatchesQueryValidator()
    {
        _ = RuleFor(q => q.Filter.Status)
            .Must(value => Statuses.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.Status))
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Filter.PerPage)
            .Must(value => PayableInputs.Number(value) is >= 1 and <= 100)
            .WithMessage("The per page field must be an integer between 1 and 100.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.PerPage))
            .OverridePropertyName("per_page");
        _ = RuleFor(q => q.Filter.Page)
            .Must(value => PayableInputs.Number(value) is >= 1)
            .WithMessage("The page field must be an integer of at least 1.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.Page))
            .OverridePropertyName("page");
    }
}
