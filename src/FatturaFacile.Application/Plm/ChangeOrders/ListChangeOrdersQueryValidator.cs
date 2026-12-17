// <copyright file="ListChangeOrdersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates the filters.</summary>
public sealed class ListChangeOrdersQueryValidator : AbstractValidator<ListChangeOrdersQuery>
{
    private static readonly string[] Booleans = ["1", "0", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="ListChangeOrdersQueryValidator"/> class.</summary>
    public ListChangeOrdersQueryValidator()
    {
        this.Check((query, failures) =>
        {
            Filter(failures, "status", query.Status, ChangeOrderVocabulary.Statuses);
            Filter(failures, "priority", query.Priority, ChangeOrderVocabulary.Priorities);
            Filter(failures, "change_type", query.ChangeType, ChangeOrderVocabulary.ChangeTypes);
            Filter(failures, "awaiting_me", query.AwaitingMe, Booleans);
            if (query.Search?.Length > 100)
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }

    private static void Filter(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value))
        {
            ContractRules.OneOf(failures, field, new Optional<string?>(value), Presence.Optional, allowed);
        }
    }
}
